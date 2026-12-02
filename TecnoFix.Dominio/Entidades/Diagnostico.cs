using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Diagnostico
{
    public int DiagnosticoId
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
    [Required, StringLength(2000)] public string Hallazgo { get; set; } = "";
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
