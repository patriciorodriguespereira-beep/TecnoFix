using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TecnoFix.Dominio.Entidades;

public class Auditoria
{
    public long AuditoriaId
    {
        get; set;
    }
    public int? UsuarioId
    {
        get; set;
    }
    [Required, StringLength(60)] public string Entidad { get; set; } = "";
    [Required, StringLength(50)] public string EntidadId { get; set; } = "";
    [Required, StringLength(40)] public string Accion { get; set; } = "";
    public DateTime Fecha { get; set; } = DateTime.Now;
    public Guid Correlacion { get; set; } = Guid.NewGuid();
    public Usuario? Usuario
    {
        get; set;
    }
}
