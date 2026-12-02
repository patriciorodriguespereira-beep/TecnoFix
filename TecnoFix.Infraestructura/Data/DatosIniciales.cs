using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Dominio.Entidades;

namespace TecnoFix.Infraestructura.Data;

public static class DatosIniciales
{
    public static async Task CrearUsuariosAsync(TecnoFixDbContext db, IPasswordService passwords)
    {
        var cuentas = new[]
        {
            new { Nombre = "Administrador", Usuario = "administrador", Rol = Roles.Administrador },
            new { Nombre = "Recepción", Usuario = "recepcion", Rol = Roles.Recepcionista },
            new { Nombre = "Técnico 1", Usuario = "tecnico1", Rol = Roles.Tecnico },
            new { Nombre = "Técnico 2", Usuario = "tecnico2", Rol = Roles.Tecnico }
        };

        await using var transaccion = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        foreach (var cuenta in cuentas)
        {
            if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == cuenta.Usuario))
                continue;

            db.Usuarios.Add(new Usuario
            {
                Nombre = cuenta.Nombre,
                NombreUsuario = cuenta.Usuario,
                Hash = passwords.Hash(cuenta.Usuario),
                Rol = cuenta.Rol,
                Activo = true
            });
            db.Auditorias.Add(new Auditoria
            {
                Entidad = "Usuario",
                EntidadId = cuenta.Usuario,
                Accion = "Creación de cuenta inicial"
            });
        }
        await db.SaveChangesAsync();
        await transaccion.CommitAsync();
    }
}
