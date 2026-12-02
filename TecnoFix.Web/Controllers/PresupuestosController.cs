using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Dominio.Entidades;
using TecnoFix.Web.ViewModels;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Recepcionista)]
public class PresupuestosController : BaseController
{
    private readonly OrdenService servicio;

    public PresupuestosController(OrdenService servicio)
    {
        this.servicio = servicio;
    }

    public IActionResult Index() => RedirectToAction("Index", "Ordenes", new { estado = Estados.Esperando });
    public async Task<IActionResult> Editar(int id)
    {
        var orden = await servicio.ObtenerAsync(id, UsuarioId, Rol);
        var model = new PresupuestoViewModel { OrdenId = id, Orden = orden, VersionFila = Convert.ToBase64String(orden.VersionFila) };
        if (orden.PresupuestoVigente != null)
            model.Lineas = orden.PresupuestoVigente.Detalles.Select(d => new LineaPresupuestoViewModel { Concepto = d.Concepto, Cantidad = d.Cantidad, Precio = d.Precio }).ToList();
        while (model.Lineas.Count < 6)
            model.Lineas.Add(new());
        return View(model);
    }
    [HttpPost]
    public async Task<IActionResult> Editar(int id, PresupuestoViewModel model)
    {
        if (id != model.OrdenId)
            return BadRequest();
        if (model.Lineas.Count > 30)
            throw new InvalidOperationException("El presupuesto admite hasta treinta conceptos.");
        var lineas = model.Lineas.Where(d => !string.IsNullOrWhiteSpace(d.Concepto) || d.Cantidad.HasValue || d.Precio.HasValue).ToList();
        if (lineas.Any(d => string.IsNullOrWhiteSpace(d.Concepto) || !d.Cantidad.HasValue || !d.Precio.HasValue))
            ModelState.AddModelError("", "Complete concepto, cantidad y precio en cada fila utilizada.");
        if (!ModelState.IsValid)
        {
            model.Orden = await servicio.ObtenerAsync(id, UsuarioId, Rol);
            return View(model);
        }
        await servicio.PresupuestarAsync(id, model.VersionFila, lineas.Select(d => new DetallePresupuesto { Concepto = d.Concepto!.Trim(), Cantidad = d.Cantidad!.Value, Precio = d.Precio!.Value }).ToList(), UsuarioId);
        TempData["Mensaje"] = "Nueva versión del presupuesto emitida.";
        return RedirectToAction("Details", "Ordenes", new
        {
            id
        });
    }
    [HttpPost]
    public async Task<IActionResult> Decidir(int id, string versionFila, int presupuestoId, string versionPresupuesto, string decision, string medio, string evidencia)
    {
        if (medio?.Length > 30 || evidencia?.Length > 500)
            throw new InvalidOperationException("Revise la longitud del medio y de la evidencia.");
        await servicio.DecidirAsync(id, versionFila, presupuestoId, versionPresupuesto, decision, medio ?? "", evidencia ?? "", UsuarioId);
        TempData["Mensaje"] = "Decisión del cliente registrada.";
        return RedirectToAction("Details", "Ordenes", new
        {
            id
        });
    }
}
