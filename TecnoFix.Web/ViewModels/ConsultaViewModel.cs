using System.ComponentModel.DataAnnotations;
namespace TecnoFix.Web.ViewModels;

public class ConsultaViewModel
{
    [Required(ErrorMessage = "Ingrese el código de la orden."), StringLength(30)] public string Codigo { get; set; } = "";
    [Required(ErrorMessage = "Ingrese la clave privada."), StringLength(64), DataType(DataType.Password)] public string Clave { get; set; } = "";
    public string? Estado
    {
        get; set;
    }
    public DateTime? FechaPromesa
    {
        get; set;
    }
}
