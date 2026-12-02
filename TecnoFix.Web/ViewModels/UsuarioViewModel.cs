using System.ComponentModel.DataAnnotations;
namespace TecnoFix.Web.ViewModels;

public class UsuarioViewModel
{
    public int UsuarioId
    {
        get; set;
    }
    [Required(ErrorMessage = "Ingrese el nombre."), StringLength(120)] public string Nombre { get; set; } = "";
    [Required(ErrorMessage = "Ingrese el usuario."), StringLength(50)] public string NombreUsuario { get; set; } = "";
    [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres."), DataType(DataType.Password)]
    public string? Password
    {
        get; set;
    }
    [Required] public string Rol { get; set; } = "";
    public bool Activo { get; set; } = true;
}
