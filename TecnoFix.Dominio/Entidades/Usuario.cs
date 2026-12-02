using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Usuario
{
    public int UsuarioId
    {
        get; set;
    }
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    [Required, StringLength(50)] public string NombreUsuario { get; set; } = "";
    [Required, StringLength(500)] public string Hash { get; set; } = "";
    [Required, StringLength(20)] public string Rol { get; set; } = "";
    public bool Activo { get; set; } = true;
}
