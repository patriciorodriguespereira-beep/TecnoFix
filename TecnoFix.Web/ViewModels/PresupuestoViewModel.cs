using System.ComponentModel.DataAnnotations;
using TecnoFix.Dominio.Entidades;
namespace TecnoFix.Web.ViewModels;

public class PresupuestoViewModel
{
    public int OrdenId
    {
        get; set;
    }
    public string VersionFila { get; set; } = "";
    public OrdenServicio? Orden
    {
        get; set;
    }
    public List<LineaPresupuestoViewModel> Lineas { get; set; } = [new(), new(), new(), new(), new(), new()];
}
public class LineaPresupuestoViewModel
{
    [StringLength(200)]
    public string? Concepto
    {
        get; set;
    }
    public decimal? Cantidad
    {
        get; set;
    }
    public decimal? Precio
    {
        get; set;
    }
}
