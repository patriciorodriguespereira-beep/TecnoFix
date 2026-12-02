using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Pago
{
    public int PagoId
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
    public decimal Monto
    {
        get; set;
    }
    [Required, StringLength(30)] public string Metodo { get; set; } = "";
    [Required, StringLength(80)] public string Referencia { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
    public OrdenServicio? Orden
    {
        get; set;
    }
    public Usuario? Usuario
    {
        get; set;
    }
}
