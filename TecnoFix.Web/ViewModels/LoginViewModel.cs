using System.ComponentModel.DataAnnotations;
namespace TecnoFix.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingrese su usuario."), StringLength(50)] public string Usuario { get; set; } = "";
    [Required(ErrorMessage = "Ingrese su contraseña."), DataType(DataType.Password), StringLength(100)] public string Password { get; set; } = "";
    public string? ReturnUrl
    {
        get; set;
    }
}
