using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TecnoFix.Dominio.Entidades;
namespace TecnoFix.Aplicacion.Interfaces;

public interface ITecnoFixDatos
{
    DbSet<Cliente> Clientes
    {
        get;
    }
    DbSet<Equipo> Equipos
    {
        get;
    }
    DbSet<Usuario> Usuarios
    {
        get;
    }
    DbSet<OrdenServicio> Ordenes
    {
        get;
    }
    DbSet<Diagnostico> Diagnosticos
    {
        get;
    }
    DbSet<Presupuesto> Presupuestos
    {
        get;
    }
    DbSet<DetallePresupuesto> DetallesPresupuesto
    {
        get;
    }
    DbSet<Reparacion> Reparaciones
    {
        get;
    }
    DbSet<Pago> Pagos
    {
        get;
    }
    DbSet<HistorialEstado> HistorialEstados
    {
        get;
    }
    DbSet<Auditoria> Auditorias
    {
        get;
    }
    Task<int> GuardarAsync();
    Task<IDbContextTransaction> IniciarTransaccionAsync();
}
