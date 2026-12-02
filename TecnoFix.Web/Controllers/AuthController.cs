using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Web.ViewModels;
namespace TecnoFix.Web.Controllers;

public class AuthController : BaseController
{
    private readonly ITecnoFixDatos db;
    private readonly IPasswordService passwords;
    private readonly OrdenService servicio;

    public AuthController(ITecnoFixDatos db, IPasswordService passwords, OrdenService servicio)
    {
        this.db = db;
        this.passwords = passwords;
        this.servicio = servicio;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }
    [AllowAnonymous, HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(u => u.NombreUsuario == model.Usuario.Trim());
        if (usuario == null || !usuario.Activo || !passwords.Verify(model.Password, usuario.Hash))
        {
            await servicio.AuditarAsync(null, "Seguridad", "Acceso", "Inicio de sesión rechazado");
            await db.GuardarAsync();
            ModelState.AddModelError("", "Usuario o contraseña incorrectos, o cuenta no disponible.");
            return View(model);
        }
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()), new(ClaimTypes.Name, usuario.NombreUsuario), new(ClaimTypes.Role, usuario.Rol) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)), new AuthenticationProperties { IsPersistent = false });
        await servicio.AuditarAsync(usuario.UsuarioId, "Seguridad", usuario.UsuarioId.ToString(), "Inicio de sesión");
        await db.GuardarAsync();
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);
        return RedirectToAction("Index", "Ordenes");
    }
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await servicio.AuditarAsync(UsuarioId, "Seguridad", UsuarioId.ToString(), "Cierre de sesión");
        await db.GuardarAsync();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
    public async Task<IActionResult> AccessDenied()
    {
        await servicio.AuditarAsync(UsuarioId, "Seguridad", "Permisos", "Acceso denegado");
        await db.GuardarAsync();
        Response.StatusCode = 403;
        return View();
    }
}
