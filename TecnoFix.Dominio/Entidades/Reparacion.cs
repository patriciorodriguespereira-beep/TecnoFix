using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Reparacion
{
    public int ReparacionId
    {
        get; set;
    }
    public int OrdenId
    {
        get; set;
    }
    public int TecnicoId
    {
        get; set;
    }
    [Required, StringLength(2000)] public string Trabajo { get; set; } = "";
    [StringLength(1000)]
    public string? Prueba
    {
        get; set;
    }
    [StringLength(20)]
    public string? Resultado
    {
        get; set;
    }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public OrdenServicio? Orden
    {
        get; set;
    }
    public Usuario? Tecnico
    {
        get; set;
    }
}
