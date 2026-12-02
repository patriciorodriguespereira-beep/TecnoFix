using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Dominio.Entidades;
using TecnoFix.Web.ViewModels;
namespace TecnoFix.Web.Controllers;

public class OrdenesController : BaseController
{
    private readonly ITecnoFixDatos db;
    private readonly OrdenService servicio;

    public OrdenesController(ITecnoFixDatos db, OrdenService servicio)
    {
        this.db = db;
        this.servicio = servicio;
    }

    public async Task<IActionResult> Index(string? buscar, string? estado, bool vencidas = false, int pagina = 1)
    {
        var consulta = db.Ordenes.AsNoTracking().Include(o => o.Equipo).ThenInclude(e => e!.Cliente).Include(o => o.Tecnico).AsQueryable();
        if (Rol == Roles.Tecnico)
            consulta = consulta.Where(o => o.TecnicoId == UsuarioId);
        if (!string.IsNullOrWhiteSpace(buscar))
            consulta = consulta.Where(o => o.Codigo.Contains(buscar) || o.Equipo!.Cliente!.Nombres.Contains(buscar) || o.Equipo.Serie!.Contains(buscar));
        if (!string.IsNullOrWhiteSpace(estado))
            consulta = consulta.Where(o => o.Estado == estado);
        if (vencidas)
            consulta = consulta.Where(o => o.Estado != Estados.Entregado && o.FechaPromesa < DateTime.Today);
        int total = await consulta.CountAsync();
        pagina = Math.Clamp(pagina, 1, Math.Max(1, (int)Math.Ceiling(total / 20m)));
        return View(new ListaOrdenesViewModel { Ordenes = await consulta.OrderByDescending(o => o.FechaIngreso).Skip((pagina - 1) * 20).Take(20).ToListAsync(), Total = total, Pagina = pagina, Buscar = buscar, Estado = estado, Vencidas = vencidas });
    }
    public async Task<IActionResult> Details(int id)
    {
        var orden = await servicio.ObtenerAsync(id, UsuarioId, Rol);
        ViewBag.Tecnicos = await db.Usuarios.Where(u => u.Activo && u.Rol == Roles.Tecnico).OrderBy(u => u.Nombre).Select(u => new SelectListItem(u.Nombre, u.UsuarioId.ToString())).ToListAsync();
        return View(orden);
    }
    [Authorize(Roles = Roles.Recepcionista)]
    public async Task<IActionResult> Crear(int? clienteId)
    {
        var model = new RecepcionViewModel { ClienteId = clienteId ?? 0 };
        await CargarListas(model);
        return View(model);
    }
    [HttpPost, Authorize(Roles = Roles.Recepcionista)]
    public async Task<IActionResult> Crear(RecepcionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarListas(model);
            return View(model);
        }
        try
        {
            var resultado = await servicio.RecibirAsync(model.ClienteId, model.EquipoId, new Equipo { Tipo = model.Tipo ?? "", Marca = model.Marca ?? "", Modelo = model.Modelo ?? "", Serie = string.IsNullOrWhiteSpace(model.Serie) ? null : model.Serie.Trim() }, model.Falla, model.Accesorios, model.Condicion, model.FechaPromesa, model.IdOperacion, UsuarioId);
            if (resultado.Clave != null)
                TempData["ClaveConsulta"] = resultado.Clave;
            TempData["Mensaje"] = "Recepción registrada.";
            return RedirectToAction("Constancia", new
            {
                id = resultado.Id
            });
        }
        catch (InvalidOperationException e) { ModelState.AddModelError("", e.Message); await CargarListas(model); return View(model); }
        catch (DbUpdateException)
        {
            var existente = await db.Ordenes.AsNoTracking().SingleOrDefaultAsync(o => o.IdOperacion == model.IdOperacion);
            if (existente != null)
                return RedirectToAction("Constancia", new
                {
                    id = existente.OrdenServicioId
                });
            throw;
        }
    }
    private async Task CargarListas(RecepcionViewModel model)
    {
        model.Clientes = await db.Clientes.AsNoTracking().OrderBy(c => c.Nombres).Select(c => new SelectListItem(c.Nombres + " - " + c.Telefono, c.ClienteId.ToString())).ToListAsync();
        model.Equipos = await db.Equipos.AsNoTracking().Include(e => e.Cliente).OrderBy(e => e.Cliente!.Nombres).Select(e => new SelectListItem(e.Cliente!.Nombres + ": " + e.Marca + " " + e.Modelo + " / " + (e.Serie ?? "sin serie"), e.EquipoId.ToString())).ToListAsync();
    }
    [HttpPost, Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Asignar(int id, string versionFila, int tecnicoId, DateTime fechaPromesa, string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo) || motivo.Length > 350)
            throw new InvalidOperationException("Ingrese un motivo de hasta 350 caracteres.");
        await servicio.AsignarAsync(id, versionFila, tecnicoId, fechaPromesa, motivo, UsuarioId);
        TempData["Mensaje"] = "Asignación y fecha registradas.";
        return RedirectToAction("Details", new
        {
            id
        });
    }
    [Authorize(Roles = Roles.Recepcionista)]
    public async Task<IActionResult> Constancia(int id) => View(await servicio.ObtenerAsync(id, UsuarioId, Rol));
    [HttpPost, Authorize(Roles = Roles.Recepcionista)]
    public async Task<IActionResult> RenovarClave(int id, string versionFila)
    {
        TempData["ClaveConsulta"] = await servicio.RenovarClaveAsync(id, versionFila, UsuarioId);
        TempData["Mensaje"] = "Clave renovada. La anterior dejó de funcionar.";
        return RedirectToAction("Constancia", new
        {
            id
        });
    }
}
