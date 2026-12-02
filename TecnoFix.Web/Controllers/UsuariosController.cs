using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Dominio.Entidades;
using TecnoFix.Web.ViewModels;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class UsuariosController : BaseController
{
    private readonly ITecnoFixDatos db;
    private readonly IPasswordService passwords;
    private readonly OrdenService servicio;

    public UsuariosController(ITecnoFixDatos db, IPasswordService passwords, OrdenService servicio)
    {
        this.db = db;
        this.passwords = passwords;
        this.servicio = servicio;
    }

    public async Task<IActionResult> Index() => View(await db.Usuarios.AsNoTracking().OrderBy(u => u.Nombre).ToListAsync());
    public IActionResult Crear() => View("Editar", new UsuarioViewModel { Rol = Roles.Recepcionista });
    public async Task<IActionResult> Editar(int id)
    {
        var u = await db.Usuarios.FindAsync(id);
        if (u == null)
            return NotFound();
        return View(new UsuarioViewModel { UsuarioId = u.UsuarioId, Nombre = u.Nombre, NombreUsuario = u.NombreUsuario, Rol = u.Rol, Activo = u.Activo });
    }
    [HttpPost]
    public async Task<IActionResult> Guardar(UsuarioViewModel model)
    {
        if (!Roles.Todos.Contains(model.Rol))
            ModelState.AddModelError("Rol", "Seleccione un rol válido.");
        if (model.UsuarioId == 0 && string.IsNullOrWhiteSpace(model.Password))
            ModelState.AddModelError("Password", "Ingrese una contraseña de al menos ocho caracteres.");
        if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == model.NombreUsuario.Trim() && u.UsuarioId != model.UsuarioId))
            ModelState.AddModelError("NombreUsuario", "El nombre de usuario ya está registrado.");
        if (!ModelState.IsValid)
            return View("Editar", model);
        await using var tx = await db.IniciarTransaccionAsync();
        var usuario = model.UsuarioId == 0 ? new Usuario() : await db.Usuarios.FindAsync(model.UsuarioId) ?? throw new KeyNotFoundException();
        if (usuario.Rol == Roles.Administrador && usuario.Activo && (!model.Activo || model.Rol != Roles.Administrador) && await db.Usuarios.CountAsync(u => u.Activo && u.Rol == Roles.Administrador) <= 1)
            throw new InvalidOperationException("No se puede desactivar ni cambiar el rol del último administrador activo.");
        if (usuario.Rol == Roles.Tecnico && (!model.Activo || model.Rol != Roles.Tecnico) && await db.Ordenes.AnyAsync(o => o.TecnicoId == usuario.UsuarioId && o.Estado != Estados.Entregado))
            throw new InvalidOperationException("Reasigne las órdenes abiertas antes de desactivar o cambiar el rol del técnico.");
        usuario.Nombre = model.Nombre.Trim();
        usuario.NombreUsuario = model.NombreUsuario.Trim();
        usuario.Rol = model.Rol;
        usuario.Activo = model.Activo;
        if (!string.IsNullOrWhiteSpace(model.Password))
            usuario.Hash = passwords.Hash(model.Password);
        if (model.UsuarioId == 0)
            db.Usuarios.Add(usuario);
        await db.GuardarAsync();
        await servicio.AuditarAsync(UsuarioId, "Usuario", usuario.UsuarioId.ToString(), "Administración de usuario");
        await db.GuardarAsync();
        await tx.CommitAsync();
        TempData["Mensaje"] = "Usuario guardado.";
        return RedirectToAction("Index");
    }
}
