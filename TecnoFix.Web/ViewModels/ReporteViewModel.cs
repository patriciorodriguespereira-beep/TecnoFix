namespace TecnoFix.Web.ViewModels;

public class ReporteViewModel
{
    public DateTime Desde { get; set; } = DateTime.Today.AddMonths(-1);
    public DateTime Hasta { get; set; } = DateTime.Today;
    public string? Estado
    {
        get; set;
    }
    public int TotalOrdenes
    {
        get; set;
    }
    public int Vencidas
    {
        get; set;
    }
    public decimal TotalPagos
    {
        get; set;
    }
    public List<FilaReporte> Filas { get; set; } = [];
}
public class FilaReporte
{
    public string Codigo { get; set; } = "";
    public string Equipo { get; set; } = "";
    public string Tecnico { get; set; } = "";
    public string Estado { get; set; } = "";
    public DateTime Ingreso
    {
        get; set;
    }
    public DateTime Promesa
    {
        get; set;
    }
    public decimal Total
    {
        get; set;
    }
    public decimal Pagado
    {
        get; set;
    }
    public decimal Saldo => Total - Pagado;
}
