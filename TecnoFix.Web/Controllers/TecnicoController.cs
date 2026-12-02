using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Dominio.Constantes;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Tecnico)]
public class TecnicoController : BaseController
{
    private readonly OrdenService servicio;

    public TecnicoController(OrdenService servicio)
    {
        this.servicio = servicio;
    }

    public IActionResult Index() => RedirectToAction("Index", "Ordenes");
    public async Task<IActionResult> Details(int id) => View(await servicio.ObtenerAsync(id, UsuarioId, Rol));
    [HttpPost]
    public async Task<IActionResult> Diagnostico(int id, string versionFila, string hallazgo)
    {
        if (string.IsNullOrWhiteSpace(hallazgo) || hallazgo.Length > 2000)
            throw new InvalidOperationException("Ingrese un diagnóstico de hasta 2000 caracteres.");
        await servicio.DiagnosticarAsync(id, versionFila, hallazgo, UsuarioId);
        TempData["Mensaje"] = "Diagnóstico registrado.";
        return RedirectToAction("Details", new
        {
            id
        });
    }
    [HttpPost]
    public async Task<IActionResult> Iniciar(int id, string versionFila)
    {
        await servicio.IniciarAsync(id, versionFila, UsuarioId);
        TempData["Mensaje"] = "Reparación iniciada.";
        return RedirectToAction("Details", new
        {
            id
        });
    }
    [HttpPost]
    public async Task<IActionResult> Trabajo(int id, string versionFila, string trabajo)
    {
        if (string.IsNullOrWhiteSpace(trabajo) || trabajo.Length > 2000)
            throw new InvalidOperationException("Describa el trabajo en un máximo de 2000 caracteres.");
        await servicio.TrabajoAsync(id, versionFila, trabajo, UsuarioId);
        TempData["Mensaje"] = "Trabajo registrado. Orden enviada a verificación.";
        return RedirectToAction("Details", new
        {
            id
        });
    }
    [HttpPost]
    public async Task<IActionResult> Verificar(int id, string versionFila, string prueba, bool aprobada)
    {
        if (string.IsNullOrWhiteSpace(prueba) || prueba.Length > 1000)
            throw new InvalidOperationException("Describa la prueba en un máximo de 1000 caracteres.");
        await servicio.VerificarAsync(id, versionFila, prueba, aprobada, UsuarioId);
        TempData["Mensaje"] = aprobada ? "Prueba aprobada. Equipo listo para entrega." : "Prueba fallida. La orden vuelve a reparación.";
        return RedirectToAction("Details", new
        {
            id
        });
    }
}
