using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class HistorialEstado
{
    public int HistorialEstadoId
    {
        get; set;
    }
    public int OrdenId
    {
        get; set;
    }
    public int UsuarioId
    {
        get; set;
    }
    [StringLength(30)]
    public string? EstadoAnterior
    {
        get; set;
    }
    [Required, StringLength(30)] public string EstadoNuevo { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
    [Required, StringLength(500)] public string Motivo { get; set; } = "";
    public OrdenServicio? Orden
    {
        get; set;
    }
    public Usuario? Usuario
    {
        get; set;
    }
}
