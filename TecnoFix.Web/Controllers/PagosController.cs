using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Recepcionista)]
public class PagosController : BaseController
{
    private readonly OrdenService servicio;

    public PagosController(OrdenService servicio)
    {
        this.servicio = servicio;
    }

    public IActionResult Index() => RedirectToAction("Index", "Ordenes", new { estado = Estados.Listo });
    public async Task<IActionResult> Details(int id) => View(await servicio.ObtenerAsync(id, UsuarioId, Rol));
    [HttpPost]
    public async Task<IActionResult> Registrar(int id, string versionFila, decimal monto, string metodo, string referencia)
    {
        if (!ModelState.IsValid)
            throw new InvalidOperationException("Ingrese un monto válido.");
        if (metodo?.Length > 30 || referencia?.Length > 80)
            throw new InvalidOperationException("Revise el medio y la referencia de pago.");
        await servicio.PagarAsync(id, versionFila, monto, metodo ?? "", referencia ?? "", UsuarioId);
        TempData["Mensaje"] = "Pago registrado.";
        return RedirectToAction("Details", new
        {
            id
        });
    }
    [HttpPost]
    public async Task<IActionResult> Entregar(int id, string versionFila, string receptor, bool accesoriosVerificados)
    {
        if (receptor?.Length > 120)
            throw new InvalidOperationException("El nombre del receptor admite hasta 120 caracteres.");
        await servicio.EntregarAsync(id, versionFila, receptor ?? "", accesoriosVerificados, UsuarioId);
        TempData["Mensaje"] = "Entrega registrada.";
        return RedirectToAction("Constancia", "Ordenes", new
        {
            id
        });
    }
}
