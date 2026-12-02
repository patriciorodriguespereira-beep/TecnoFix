using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Web.ViewModels;
namespace TecnoFix.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class ReportesController : BaseController
{
    private readonly ITecnoFixDatos db;

    public ReportesController(ITecnoFixDatos db)
    {
        this.db = db;
    }

    public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, string? estado)
    {
        if (desde.HasValue && hasta.HasValue && hasta.Value.Date < desde.Value.Date)
        {
            ModelState.AddModelError("Hasta", "La fecha final no puede ser anterior a la inicial.");
            return View(new ReporteViewModel { Desde = desde.Value.Date, Hasta = hasta.Value.Date, Estado = estado });
        }
        var model = await Obtener(desde, hasta, estado);
        return View(model);
    }
    private async Task<ReporteViewModel> Obtener(DateTime? desde, DateTime? hasta, string? estado)
    {
        var model = new ReporteViewModel { Desde = (desde ?? DateTime.Today.AddMonths(-1)).Date, Hasta = (hasta ?? DateTime.Today).Date, Estado = estado };
        if (model.Hasta < model.Desde)
            throw new InvalidOperationException("La fecha final no puede ser anterior a la inicial.");
        var fin = model.Hasta.AddDays(1);
        var q = db.Ordenes.AsNoTracking().Where(o => o.FechaIngreso >= model.Desde && o.FechaIngreso < fin);
        if (!string.IsNullOrEmpty(estado))
            q = q.Where(o => o.Estado == estado);
        var ordenes = await q.OrderByDescending(o => o.FechaIngreso)
            .Include(o => o.Equipo).Include(o => o.Tecnico)
            .Include(o => o.Presupuestos).ThenInclude(p => p.Detalles)
            .Include(o => o.Pagos).AsSplitQuery().ToListAsync();
        var lista = ordenes.Select(o => new FilaReporte
        {
            Codigo = o.Codigo,
            Equipo = o.Equipo!.Marca + " " + o.Equipo.Modelo,
            Tecnico = o.Tecnico == null ? "Sin asignar" : o.Tecnico.Nombre,
            Estado = o.Estado,
            Ingreso = o.FechaIngreso,
            Promesa = o.FechaPromesa,
            Total = o.Total,
            Pagado = o.Pagado
        }).ToList();
        model.Filas = lista;
        model.TotalOrdenes = lista.Count;
        model.Vencidas = lista.Count(o => o.Estado != Estados.Entregado && o.Promesa < DateTime.Today);
        model.TotalPagos = await db.Pagos.Where(p => p.Fecha >= model.Desde && p.Fecha < fin && (string.IsNullOrEmpty(estado) || p.Orden!.Estado == estado)).SumAsync(p => (decimal?)p.Monto) ?? 0;
        return model;
    }
    public async Task<IActionResult> Exportar(DateTime? desde, DateTime? hasta, string? estado)
    {
        if (desde.HasValue && hasta.HasValue && hasta.Value.Date < desde.Value.Date)
            return RedirectToAction("Index", new { desde, hasta, estado });
        var model = await Obtener(desde, hasta, estado);
        var csv = new StringBuilder("Código;Equipo;Técnico;Estado;Ingreso;Fecha prometida;Total aprobado;Pagado;Saldo\r\n");
        foreach (var f in model.Filas)
            csv.AppendLine(string.Join(";", new[] { Celda(f.Codigo), Celda(f.Equipo), Celda(f.Tecnico), Celda(f.Estado), f.Ingreso.ToString("dd/MM/yyyy"), f.Promesa.ToString("dd/MM/yyyy"), f.Total.ToString("0.00", CultureInfo.InvariantCulture), f.Pagado.ToString("0.00", CultureInfo.InvariantCulture), f.Saldo.ToString("0.00", CultureInfo.InvariantCulture) }));
        return File(Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv.ToString())).ToArray(), "text/csv; charset=utf-8", "TecnoFix_ordenes.csv");
    }
    private static string Celda(string texto)
    {
        if (texto.Length > 0 && "=+-@\t\r".Contains(texto[0]))
            texto = "'" + texto;
        return "\"" + texto.Replace("\"", "\"\"") + "\"";
    }
    public async Task<IActionResult> Auditoria(int pagina = 1)
    {
        int total = await db.Auditorias.CountAsync();
        pagina = Math.Clamp(pagina, 1, Math.Max(1, (int)Math.Ceiling(total / 30m)));
        ViewBag.Pagina = pagina;
        ViewBag.Paginas = Math.Max(1, (int)Math.Ceiling(total / 30m));
        return View(await db.Auditorias.AsNoTracking().Include(a => a.Usuario).OrderByDescending(a => a.AuditoriaId).Skip((pagina - 1) * 30).Take(30).ToListAsync());
    }
}
