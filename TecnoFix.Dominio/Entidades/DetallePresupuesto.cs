using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class DetallePresupuesto
{
    public int DetallePresupuestoId
    {
        get; set;
    }
    public int PresupuestoId
    {
        get; set;
    }
    [Required, StringLength(200)] public string Concepto { get; set; } = "";
    public decimal Cantidad
    {
        get; set;
    }
    public decimal Precio
    {
        get; set;
    }
    public Presupuesto? Presupuesto
    {
        get; set;
    }
    [NotMapped] public decimal Subtotal => decimal.Round(Cantidad * Precio, 2, MidpointRounding.AwayFromZero);
}
