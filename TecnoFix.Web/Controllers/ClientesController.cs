using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Dominio.Entidades;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Recepcionista)]
public class ClientesController : BaseController
{
    private readonly ITecnoFixDatos db;
    private readonly OrdenService servicio;

    public ClientesController(ITecnoFixDatos db, OrdenService servicio)
    {
        this.db = db;
        this.servicio = servicio;
    }

    public async Task<IActionResult> Index(string? buscar, int pagina = 1)
    {
        var q = db.Clientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(buscar))
            q = q.Where(c => c.Nombres.Contains(buscar) || c.Documento!.Contains(buscar) || c.Telefono.Contains(buscar));
        int total = await q.CountAsync();
        pagina = Math.Clamp(pagina, 1, Math.Max(1, (int)Math.Ceiling(total / 20m)));
        ViewBag.Buscar = buscar;
        ViewBag.Pagina = pagina;
        ViewBag.Paginas = Math.Max(1, (int)Math.Ceiling(total / 20m));
        return View(await q.OrderBy(c => c.Nombres).Skip((pagina - 1) * 20).Take(20).ToListAsync());
    }
    public IActionResult Crear() => View("Editar", new Cliente());
    public async Task<IActionResult> Editar(int id) => View(await db.Clientes.FindAsync(id) ?? throw new KeyNotFoundException());
    [HttpPost]
    public async Task<IActionResult> Guardar(Cliente model)
    {
        model.Documento = string.IsNullOrWhiteSpace(model.Documento) ? null : model.Documento.Trim();
        model.Correo = string.IsNullOrWhiteSpace(model.Correo) ? null : model.Correo.Trim();
        if (model.Documento != null && await db.Clientes.AnyAsync(c => c.Documento == model.Documento && c.ClienteId != model.ClienteId))
            ModelState.AddModelError("Documento", "Este documento ya pertenece a otro cliente. Búsquelo en la lista.");
        if (string.IsNullOrWhiteSpace(model.Nombres) || string.IsNullOrWhiteSpace(model.Telefono))
            ModelState.AddModelError("", "Nombre y teléfono son obligatorios.");
        if (!ModelState.IsValid)
            return View("Editar", model);
        var cliente = model.ClienteId == 0 ? new Cliente() : await db.Clientes.FindAsync(model.ClienteId) ?? throw new KeyNotFoundException();
        cliente.Nombres = model.Nombres.Trim();
        cliente.Telefono = model.Telefono.Trim();
        cliente.Documento = model.Documento;
        cliente.Correo = model.Correo;
        if (model.ClienteId == 0)
            db.Clientes.Add(cliente);
        await db.GuardarAsync();
        await servicio.AuditarAsync(UsuarioId, "Cliente", cliente.ClienteId.ToString(), "Guardar datos del cliente");
        await db.GuardarAsync();
        TempData["Mensaje"] = "Datos del cliente guardados.";
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Equipos(int id)
    {
        var cliente = await db.Clientes.AsNoTracking().Include(c => c.Equipos).SingleOrDefaultAsync(c => c.ClienteId == id);
        return cliente == null ? NotFound() : View(cliente);
    }
}
