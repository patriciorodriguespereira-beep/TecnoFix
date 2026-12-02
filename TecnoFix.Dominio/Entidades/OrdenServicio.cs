using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TecnoFix.Dominio.Constantes;
namespace TecnoFix.Dominio.Entidades;

public class OrdenServicio
{
    public int OrdenServicioId
    {
        get; set;
    }
    [Required, StringLength(30)] public string Codigo { get; set; } = "";
    public int EquipoId
    {
        get; set;
    }
    public int? TecnicoId
    {
        get; set;
    }
    [Required, StringLength(30)] public string Estado { get; set; } = Estados.Recibido;
    [Required, StringLength(1000)] public string Falla { get; set; } = "";
    [Required, StringLength(500)] public string Accesorios { get; set; } = "";
    [Required, StringLength(500)] public string Condicion { get; set; } = "";
    public DateTime FechaIngreso { get; set; } = DateTime.Now;
    public DateTime FechaPromesa { get; set; } = DateTime.Today.AddDays(3);
    public DateTime? FechaEntrega
    {
        get; set;
    }
    [StringLength(120)]
    public string? Receptor
    {
        get; set;
    }
    [Required, StringLength(64)] public string ClaveConsultaHash { get; set; } = "";
    public Guid IdOperacion
    {
        get; set;
    }
    public DateTime UltimoCambio { get; set; } = DateTime.Now;
    [Timestamp] public byte[] VersionFila { get; set; } = [];
    public Equipo? Equipo
    {
        get; set;
    }
    public Usuario? Tecnico
    {
        get; set;
    }
    public List<Diagnostico> Diagnosticos { get; set; } = [];
    public List<Presupuesto> Presupuestos { get; set; } = [];
    public List<Reparacion> Reparaciones { get; set; } = [];
    public List<Pago> Pagos { get; set; } = [];
    public List<HistorialEstado> Historial { get; set; } = [];
    [NotMapped] public Presupuesto? PresupuestoVigente => Presupuestos.SingleOrDefault(p => p.Vigente);
    [NotMapped] public decimal Total => PresupuestoVigente?.Estado == "Aprobado" ? PresupuestoVigente.Total : 0;
    [NotMapped] public decimal Pagado => Pagos.Sum(p => p.Monto);
    [NotMapped] public decimal Saldo => Total - Pagado;
    [NotMapped] public bool Vencida => Estado != Estados.Entregado && FechaPromesa.Date < DateTime.Today;

    public void Asignar(int tecnicoId, DateTime fecha)
    {
        if (Estado == Estados.Entregado)
            throw new InvalidOperationException("La orden ya fue entregada.");
        if (tecnicoId <= 0)
            throw new InvalidOperationException("Seleccione un técnico activo.");
        if (fecha.Date < FechaIngreso.Date)
            throw new InvalidOperationException("La fecha prometida no puede ser anterior al ingreso.");
        TecnicoId = tecnicoId;
        FechaPromesa = fecha.Date;
        if (Estado == Estados.Recibido)
            Estado = Estados.Diagnostico;
    }
    public void EmitirPresupuesto()
    {
        if (Estado != Estados.Diagnostico && Estado != Estados.Esperando && Estado != Estados.Aprobado && Estado != Estados.Rechazado)
            throw new InvalidOperationException("El estado de la orden no permite emitir un presupuesto.");
        if (Pagado > 0 || Reparaciones.Count > 0)
            throw new InvalidOperationException("No se puede sustituir un presupuesto con pagos o trabajos registrados.");
        if (Diagnosticos.Count == 0)
            throw new InvalidOperationException("Primero debe registrarse el diagnóstico.");
        Estado = Estados.Esperando;
    }
    public void Decidir(Presupuesto presupuesto, string decision)
    {
        if (Estado != Estados.Esperando || !presupuesto.Vigente || presupuesto.Estado != "Pendiente")
            throw new InvalidOperationException("El presupuesto fue modificado o ya tiene una decisión. Recargue la orden.");
        if (decision != "Aprobado" && decision != "Rechazado")
            throw new InvalidOperationException("Seleccione aprobar o rechazar.");
        presupuesto.Estado = decision;
        Estado = decision == "Aprobado" ? Estados.Aprobado : Estados.Rechazado;
    }
    public void IniciarReparacion()
    {
        if (Estado != Estados.Aprobado || PresupuestoVigente?.Estado != "Aprobado")
            throw new InvalidOperationException("No se puede iniciar la reparación sin aprobar el presupuesto vigente.");
        Estado = Estados.Reparacion;
    }
    public void TerminarTrabajo()
    {
        if (Estado != Estados.Reparacion)
            throw new InvalidOperationException("La orden debe estar en reparación.");
        Estado = Estados.Verificacion;
    }
    public void Verificar(bool aprobado)
    {
        if (Estado != Estados.Verificacion)
            throw new InvalidOperationException("La orden no está en verificación.");
        Estado = aprobado ? Estados.Listo : Estados.Reparacion;
    }
    public void ValidarPago(decimal monto)
    {
        if (Estado == Estados.Entregado || PresupuestoVigente?.Estado != "Aprobado")
            throw new InvalidOperationException("Solo se admiten pagos de una orden abierta con presupuesto aprobado.");
        if (monto <= 0 || decimal.Round(monto, 2) != monto)
            throw new InvalidOperationException("Ingrese un monto positivo con dos decimales como máximo.");
        if (monto > Saldo)
            throw new InvalidOperationException("El pago supera el saldo de la orden.");
    }
    public void Entregar(string receptor, bool accesoriosVerificados)
    {
        if (string.IsNullOrWhiteSpace(receptor))
            throw new InvalidOperationException("Identifique a la persona que recibe el equipo.");
        if (!accesoriosVerificados)
            throw new InvalidOperationException("Confirme la verificación de los accesorios.");
        bool reparada = Estado == Estados.Listo && Reparaciones.Any(r => r.Resultado == "Aprobada");
        bool devuelta = Estado == Estados.Rechazado && Reparaciones.Count == 0 && Pagado == 0;
        if (!reparada && !devuelta)
            throw new InvalidOperationException("La orden no está lista para entrega o devolución.");
        if (reparada && Saldo != 0)
            throw new InvalidOperationException("No se puede entregar un equipo con saldo pendiente.");
        Receptor = receptor.Trim();
        FechaEntrega = DateTime.Now;
        Estado = Estados.Entregado;
    }
}
