using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Cliente
{
    public int ClienteId
    {
        get; set;
    }
    [Required, StringLength(120)] public string Nombres { get; set; } = "";
    [StringLength(20)]
    public string? Documento
    {
        get; set;
    }
    [Required, StringLength(20)] public string Telefono { get; set; } = "";
    [EmailAddress, StringLength(120)]
    public string? Correo
    {
        get; set;
    }
    public List<Equipo> Equipos { get; set; } = [];
}
