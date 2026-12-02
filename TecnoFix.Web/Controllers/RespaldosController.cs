using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Infraestructura.Servicios;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class RespaldosController : BaseController
{
    private readonly RespaldoService respaldos;
    private readonly ITecnoFixDatos db;
    private readonly IPasswordService passwords;
    private readonly OrdenService servicio;

    public RespaldosController(RespaldoService respaldos, ITecnoFixDatos db, IPasswordService passwords, OrdenService servicio)
    {
        this.respaldos = respaldos;
        this.db = db;
        this.passwords = passwords;
        this.servicio = servicio;
    }

    public IActionResult Index()
    {
        Directory.CreateDirectory(respaldos.Carpeta);
        return View(new DirectoryInfo(respaldos.Carpeta).GetFiles("*.tfx").OrderByDescending(f => f.CreationTime).ToList());
    }
    [HttpPost]
    public async Task<IActionResult> Crear()
    {
        try
        {
            await respaldos.CrearAsync();
            await servicio.AuditarAsync(UsuarioId, "Respaldo", "Base", "Creación de respaldo cifrado");
            await db.GuardarAsync();
            TempData["Mensaje"] = "Respaldo cifrado creado.";
        }
        catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException or Microsoft.Data.SqlClient.SqlException) { TempData["Error"] = "No se pudo crear la copia. Revise los permisos de su usuario y del servicio SQL Server en la carpeta de respaldos."; }
        return RedirectToAction("Index");
    }
    public IActionResult Descargar(string nombre)
    {
        if (Path.GetFileName(nombre) != nombre || !nombre.EndsWith(".tfx", StringComparison.OrdinalIgnoreCase))
            return BadRequest();
        string path = Path.Combine(respaldos.Carpeta, nombre);
        if (!System.IO.File.Exists(path))
            return NotFound();
        return PhysicalFile(path, "application/octet-stream", nombre);
    }
    [HttpPost]
    public async Task<IActionResult> Clave(string password)
    {
        var usuario = await db.Usuarios.SingleAsync(u => u.UsuarioId == UsuarioId);
        if (!passwords.Verify(password ?? "", usuario.Hash))
        {
            TempData["Error"] = "Contraseña incorrecta.";
            return RedirectToAction("Index");
        }
        if (!System.IO.File.Exists(respaldos.ArchivoClave))
        {
            TempData["Error"] = "Cree primero un respaldo.";
            return RedirectToAction("Index");
        }
        return PhysicalFile(respaldos.ArchivoClave, "text/plain", "TecnoFix_recuperacion.clave");
    }
    [HttpPost, RequestSizeLimit(85000000)]
    public async Task<IActionResult> Restaurar(IFormFile? archivo, string clave, string password, string confirmacion)
    {
        var usuario = await db.Usuarios.SingleAsync(u => u.UsuarioId == UsuarioId);
        if (confirmacion != "RESTAURAR" || !passwords.Verify(password ?? "", usuario.Hash))
        {
            TempData["Error"] = "Confirme la restauración y su contraseña.";
            return RedirectToAction("Index");
        }
        if (archivo == null || archivo.Length == 0 || archivo.Length > 80000000)
        {
            TempData["Error"] = "Seleccione una copia .tfx de hasta 80 MB.";
            return RedirectToAction("Index");
        }
        try
        {
            using var memoria = new MemoryStream();
            await archivo.CopyToAsync(memoria);
            await respaldos.RestaurarAsync(memoria.ToArray(), clave ?? "");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Mensaje"] = "Base restaurada. Ingrese con una cuenta contenida en el respaldo.";
            return RedirectToAction("Login", "Auth");
        }
        catch (Exception e) when (e is System.IO.IOException or UnauthorizedAccessException or Microsoft.Data.SqlClient.SqlException) { TempData["Error"] = "No se pudo restaurar. Revise el archivo, la clave y los permisos sobre la carpeta de respaldos de SQL Server."; return RedirectToAction("Index"); }
    }
}
