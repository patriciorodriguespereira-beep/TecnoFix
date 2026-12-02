using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Presupuesto
{
    public int PresupuestoId
    {
        get; set;
    }
    public int OrdenId
    {
        get; set;
    }
    public int Version
    {
        get; set;
    }
    public bool Vigente { get; set; } = true;
    [Required, StringLength(20)] public string Estado { get; set; } = "Pendiente";
    public DateTime FechaEmision { get; set; } = DateTime.Now;
    public DateTime? FechaDecision
    {
        get; set;
    }
    [StringLength(30)]
    public string? Medio
    {
        get; set;
    }
    [StringLength(500)]
    public string? Evidencia
    {
        get; set;
    }
    public int? UsuarioDecisionId
    {
        get; set;
    }
    [Timestamp] public byte[] VersionFila { get; set; } = [];
    public OrdenServicio? Orden
    {
        get; set;
    }
    public Usuario? UsuarioDecision
    {
        get; set;
    }
    public List<DetallePresupuesto> Detalles { get; set; } = [];
    [NotMapped] public decimal Total => Detalles.Sum(d => d.Subtotal);
}
