using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Dominio.Entidades;
namespace TecnoFix.Infraestructura.Data;

public class TecnoFixDbContext : DbContext, ITecnoFixDatos
{
    public TecnoFixDbContext(DbContextOptions<TecnoFixDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<OrdenServicio> Ordenes => Set<OrdenServicio>();
    public DbSet<Diagnostico> Diagnosticos => Set<Diagnostico>();
    public DbSet<Presupuesto> Presupuestos => Set<Presupuesto>();
    public DbSet<DetallePresupuesto> DetallesPresupuesto => Set<DetallePresupuesto>();
    public DbSet<Reparacion> Reparaciones => Set<Reparacion>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<HistorialEstado> HistorialEstados => Set<HistorialEstado>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();
    public Task<int> GuardarAsync() => SaveChangesAsync();
    public Task<IDbContextTransaction> IniciarTransaccionAsync() => Database.BeginTransactionAsync(IsolationLevel.Serializable);
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Cliente>().ToTable("Cliente");
        model.Entity<Equipo>().ToTable("Equipo");
        model.Entity<Usuario>().ToTable("Usuario");
        model.Entity<OrdenServicio>().ToTable("OrdenServicio");
        model.Entity<Diagnostico>().ToTable("Diagnostico");
        model.Entity<Presupuesto>().ToTable("Presupuesto");
        model.Entity<DetallePresupuesto>().ToTable("DetallePresupuesto", t =>
        {
            t.HasCheckConstraint("CK_Detalle_Cantidad", "[Cantidad] > 0");
            t.HasCheckConstraint("CK_Detalle_Precio", "[Precio] >= 0");
        });
        model.Entity<Reparacion>().ToTable("Reparacion");
        model.Entity<Pago>().ToTable("Pago", t => t.HasCheckConstraint("CK_Pago_Monto", "[Monto] > 0"));
        model.Entity<HistorialEstado>().ToTable("HistorialEstado");
        model.Entity<Auditoria>().ToTable("Auditoria");
        model.Entity<OrdenServicio>().ToTable("OrdenServicio", t =>
        {
            t.HasCheckConstraint("CK_Orden_Fecha", "[FechaPromesa] >= CONVERT(date, [FechaIngreso])");
            t.HasCheckConstraint("CK_Orden_Estado", "[Estado] IN (N'Recibido', N'En diagnóstico', N'Esperando aprobación', N'Aprobado', N'Rechazado', N'En reparación', N'En verificación', N'Listo para entrega', N'Entregado')");
        });
        model.Entity<Usuario>().ToTable("Usuario", t => t.HasCheckConstraint("CK_Usuario_Rol", "[Rol] IN (N'Administrador', N'Recepcionista', N'Técnico')"));
        model.Entity<Cliente>().HasIndex(c => c.Documento).IsUnique().HasFilter("[Documento] IS NOT NULL");
        model.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();
        model.Entity<OrdenServicio>().HasIndex(o => o.Codigo).IsUnique();
        model.Entity<OrdenServicio>().HasIndex(o => o.IdOperacion).IsUnique();
        model.Entity<OrdenServicio>().HasIndex(o => new { o.Estado, o.FechaIngreso });
        model.Entity<OrdenServicio>().HasIndex(o => o.FechaPromesa);
        model.Entity<Presupuesto>().HasIndex(p => new { p.OrdenId, p.Version }).IsUnique();
        model.Entity<Presupuesto>().HasIndex(p => p.OrdenId).IsUnique().HasFilter("[Vigente] = 1");
        model.Entity<Pago>().HasIndex(p => p.Referencia).IsUnique();
        model.Entity<Equipo>().HasOne(e => e.Cliente).WithMany(c => c.Equipos).HasForeignKey(e => e.ClienteId);
        model.Entity<OrdenServicio>().HasOne(o => o.Equipo).WithMany(e => e.Ordenes).HasForeignKey(o => o.EquipoId);
        model.Entity<OrdenServicio>().HasOne(o => o.Tecnico).WithMany().HasForeignKey(o => o.TecnicoId);
        model.Entity<Diagnostico>().HasOne(d => d.Orden).WithMany(o => o.Diagnosticos).HasForeignKey(d => d.OrdenId);
        model.Entity<Diagnostico>().HasOne(d => d.Tecnico).WithMany().HasForeignKey(d => d.TecnicoId);
        model.Entity<Presupuesto>().HasOne(p => p.Orden).WithMany(o => o.Presupuestos).HasForeignKey(p => p.OrdenId);
        model.Entity<Presupuesto>().HasOne(p => p.UsuarioDecision).WithMany().HasForeignKey(p => p.UsuarioDecisionId);
        model.Entity<DetallePresupuesto>().HasOne(d => d.Presupuesto).WithMany(p => p.Detalles).HasForeignKey(d => d.PresupuestoId);
        model.Entity<Reparacion>().HasOne(r => r.Orden).WithMany(o => o.Reparaciones).HasForeignKey(r => r.OrdenId);
        model.Entity<Reparacion>().HasOne(r => r.Tecnico).WithMany().HasForeignKey(r => r.TecnicoId);
        model.Entity<Pago>().HasOne(p => p.Orden).WithMany(o => o.Pagos).HasForeignKey(p => p.OrdenId);
        model.Entity<Pago>().HasOne(p => p.Usuario).WithMany().HasForeignKey(p => p.UsuarioId);
        model.Entity<HistorialEstado>().HasOne(h => h.Orden).WithMany(o => o.Historial).HasForeignKey(h => h.OrdenId);
        model.Entity<HistorialEstado>().HasOne(h => h.Usuario).WithMany().HasForeignKey(h => h.UsuarioId);
        model.Entity<Auditoria>().HasOne(a => a.Usuario).WithMany().HasForeignKey(a => a.UsuarioId);
        model.Entity<DetallePresupuesto>().Property(d => d.Cantidad).HasPrecision(10, 2);
        model.Entity<DetallePresupuesto>().Property(d => d.Precio).HasPrecision(12, 2);
        model.Entity<Pago>().Property(p => p.Monto).HasPrecision(12, 2);
        foreach (var relacion in model.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            relacion.DeleteBehavior = DeleteBehavior.Restrict;
    }
}
