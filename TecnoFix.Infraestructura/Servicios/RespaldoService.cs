using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Infraestructura.Data;
namespace TecnoFix.Infraestructura.Servicios;

public class RespaldoService
{
    private static readonly object bloqueoClave = new();
    private readonly TecnoFixDbContext db;
    private readonly string carpeta;

    public RespaldoService(TecnoFixDbContext db, string carpeta)
    {
        this.db = db;
        this.carpeta = carpeta;
    }

    public string Carpeta => carpeta;
    public string ArchivoClave => Path.Combine(carpeta, "recuperacion.clave");
    public async Task<string> CrearAsync()
    {
        Directory.CreateDirectory(carpeta);
        byte[] clave;
        lock (bloqueoClave)
        {
            if (!File.Exists(ArchivoClave))
                File.WriteAllText(ArchivoClave, Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
            clave = Convert.FromBase64String(File.ReadAllText(ArchivoClave).Trim());
        }
        var cs = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        string nombre = cs.InitialCatalog;
        if (!Regex.IsMatch(nombre, "^[A-Za-z0-9_]+$"))
            throw new InvalidOperationException("El nombre de base de datos no es válido para el respaldo.");
        using var conexion = new SqlConnection(cs.ConnectionString);
        await conexion.OpenAsync();
        using var rutaCmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(4000))", conexion);
        string ruta = Convert.ToString(await rutaCmd.ExecuteScalarAsync()) ?? "";
        if (string.IsNullOrWhiteSpace(ruta))
            throw new InvalidOperationException("SQL Server no informó una carpeta para sus copias de seguridad.");
        string nombreArchivo = "TecnoFix_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        string temporal = Path.Combine(ruta, nombreArchivo + ".bak");
        using (var cmd = new SqlCommand($"BACKUP DATABASE [{nombre}] TO DISK = @ruta WITH COPY_ONLY, INIT, CHECKSUM", conexion))
        {
            cmd.CommandTimeout = 180;
            cmd.Parameters.AddWithValue("@ruta", temporal);
            await cmd.ExecuteNonQueryAsync();
        }
        byte[] datos;
        try
        {
            datos = await File.ReadAllBytesAsync(temporal);
        }
        catch (UnauthorizedAccessException) { throw new InvalidOperationException("SQL Server creó la copia. Conceda a su usuario de Windows lectura de la carpeta de respaldos de SQL Server para cifrarla."); }
        var nonce = RandomNumberGenerator.GetBytes(12);
        var tag = new byte[16];
        var cifrado = new byte[datos.Length];
        using (var aes = new AesGcm(clave, 16))
            aes.Encrypt(nonce, datos, cifrado, tag);
        string destino = Path.Combine(carpeta, nombreArchivo + ".tfx");
        await File.WriteAllBytesAsync(destino, Encoding.ASCII.GetBytes("TFX1").Concat(nonce).Concat(tag).Concat(cifrado).ToArray());
        try
        {
            File.Delete(temporal);
        }
        catch (UnauthorizedAccessException) { }
        return destino;
    }
    public async Task RestaurarAsync(byte[] archivo, string claveTexto)
    {
        if (archivo.Length < 33 || Encoding.ASCII.GetString(archivo, 0, 4) != "TFX1")
            throw new InvalidOperationException("Seleccione un respaldo .tfx válido.");
        byte[] clave;
        try
        {
            clave = Convert.FromBase64String(claveTexto.Trim());
        }
        catch (FormatException) { throw new InvalidOperationException("La clave de recuperación no tiene un formato válido."); }
        var datos = new byte[archivo.Length - 32];
        try
        {
            using var aes = new AesGcm(clave, 16);
            aes.Decrypt(archivo.AsSpan(4, 12), archivo.AsSpan(32), archivo.AsSpan(16, 16), datos);
        }
        catch (CryptographicException) { throw new InvalidOperationException("La clave no corresponde al respaldo o el archivo fue alterado."); }
        var cs = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        string nombre = cs.InitialCatalog;
        if (!Regex.IsMatch(nombre, "^[A-Za-z0-9_]+$"))
            throw new InvalidOperationException("Nombre de base de datos inválido.");
        cs.InitialCatalog = "master";
        await db.Database.CloseConnectionAsync();
        SqlConnection.ClearAllPools();
        using var conexion = new SqlConnection(cs.ConnectionString);
        await conexion.OpenAsync();
        using var rutaCmd = new SqlCommand("SELECT CAST(SERVERPROPERTY('InstanceDefaultBackupPath') AS nvarchar(4000))", conexion);
        string ruta = Convert.ToString(await rutaCmd.ExecuteScalarAsync()) ?? "";
        if (string.IsNullOrEmpty(ruta))
            throw new InvalidOperationException("No se encontró la carpeta de respaldos de SQL Server.");
        string temporal = Path.Combine(ruta, "TecnoFix_restaurar_" + Guid.NewGuid().ToString("N") + ".bak");
        await File.WriteAllBytesAsync(temporal, datos);
        try
        {
            using (var verificar = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @ruta WITH CHECKSUM", conexion))
            {
                verificar.CommandTimeout = 180;
                verificar.Parameters.AddWithValue("@ruta", temporal);
                await verificar.ExecuteNonQueryAsync();
            }
            using (var restaurar = new SqlCommand($"ALTER DATABASE [{nombre}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [{nombre}] FROM DISK = @ruta WITH REPLACE; ALTER DATABASE [{nombre}] SET MULTI_USER;", conexion))
            {
                restaurar.CommandTimeout = 300;
                restaurar.Parameters.AddWithValue("@ruta", temporal);
                await restaurar.ExecuteNonQueryAsync();
            }
        }
        finally
        {
            using var multi = new SqlCommand($"IF DB_ID(N'{nombre}') IS NOT NULL ALTER DATABASE [{nombre}] SET MULTI_USER", conexion);
            await multi.ExecuteNonQueryAsync();
            if (File.Exists(temporal))
                File.Delete(temporal);
            SqlConnection.ClearAllPools();
        }
    }
}
