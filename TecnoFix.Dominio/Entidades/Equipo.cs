using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Equipo
{
    public int EquipoId
    {
        get; set;
    }
    public int ClienteId
    {
        get; set;
    }
    [Required, StringLength(30)] public string Tipo { get; set; } = "";
    [Required, StringLength(50)] public string Marca { get; set; } = "";
    [Required, StringLength(60)] public string Modelo { get; set; } = "";
    [StringLength(80)]
    public string? Serie
    {
        get; set;
    }
    public Cliente? Cliente
    {
        get; set;
    }
    public List<OrdenServicio> Ordenes { get; set; } = [];
}
