using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Aplicacion.Servicios;
using TecnoFix.Web.ViewModels;
namespace TecnoFix.Web.Controllers;

[AllowAnonymous]
public class ConsultaController : Controller
{
    private readonly ITecnoFixDatos db;

    public ConsultaController(ITecnoFixDatos db)
    {
        this.db = db;
    }

    public IActionResult Index() => View(new ConsultaViewModel());
    [HttpPost, EnableRateLimiting("consulta")]
    public async Task<IActionResult> Index(ConsultaViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);
        var orden = await db.Ordenes.AsNoTracking().Where(o => o.Codigo == model.Codigo.Trim()).Select(o => new { o.Estado, o.FechaPromesa, o.ClaveConsultaHash }).SingleOrDefaultAsync();
        var hash = orden?.ClaveConsultaHash ?? ClaveConsulta.Hash("consulta-no-disponible");
        bool valida = ClaveConsulta.Verificar(model.Clave, hash);
        if (orden == null || !valida)
            ModelState.AddModelError("", "No se pudo realizar la consulta. Revise el código y la clave.");
        else
        {
            model.Estado = orden.Estado;
            model.FechaPromesa = orden.FechaPromesa;
        }
        model.Clave = "";
        ModelState.Remove("Clave");
        Response.Headers.CacheControl = "no-store";
        return View(model);
    }
}
