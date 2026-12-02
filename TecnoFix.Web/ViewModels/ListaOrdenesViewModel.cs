using TecnoFix.Dominio.Entidades;
namespace TecnoFix.Web.ViewModels;

public class ListaOrdenesViewModel
{
    public List<OrdenServicio> Ordenes { get; set; } = [];
    public string? Buscar
    {
        get; set;
    }
    public string? Estado
    {
        get; set;
    }
    public bool Vencidas
    {
        get; set;
    }
    public int Pagina { get; set; } = 1;
    public int Total
    {
        get; set;
    }
    public int Paginas => Math.Max(1, (int)Math.Ceiling(Total / 20m));
    public string Titulo { get; set; } = "Panel de órdenes";
    public string Destino { get; set; } = "Ordenes";
}
