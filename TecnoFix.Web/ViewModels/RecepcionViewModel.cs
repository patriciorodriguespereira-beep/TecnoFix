using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace TecnoFix.Web.ViewModels;

public class RecepcionViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId
    {
        get; set;
    }
    public int? EquipoId
    {
        get; set;
    }
    [StringLength(30)]
    public string? Tipo
    {
        get; set;
    }
    [StringLength(50)]
    public string? Marca
    {
        get; set;
    }
    [StringLength(60)]
    public string? Modelo
    {
        get; set;
    }
    [StringLength(80)]
    public string? Serie
    {
        get; set;
    }
    [Required(ErrorMessage = "Describa la falla."), StringLength(1000)] public string Falla { get; set; } = "";
    [Required(ErrorMessage = "Indique accesorios o escriba Sin accesorios."), StringLength(500)] public string Accesorios { get; set; } = "";
    [Required(ErrorMessage = "Describa la condición física."), StringLength(500)] public string Condicion { get; set; } = "";
    [DataType(DataType.Date)] public DateTime FechaPromesa { get; set; } = DateTime.Today.AddDays(3);
    public Guid IdOperacion { get; set; } = Guid.NewGuid();
    public List<SelectListItem> Clientes { get; set; } = [];
    public List<SelectListItem> Equipos { get; set; } = [];
}
