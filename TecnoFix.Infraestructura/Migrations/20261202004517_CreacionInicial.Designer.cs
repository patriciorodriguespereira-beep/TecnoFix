using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TecnoFix.Infraestructura.Data;

#nullable disable

namespace TecnoFix.Infraestructura.Migrations
{
    [DbContext(typeof(TecnoFixDbContext))]
    [Migration("20261202004517_CreacionInicial")]
    partial class CreacionInicial
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Auditoria", b =>
                {
                    b.Property<long>("AuditoriaId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<long>("AuditoriaId"));

                    b.Property<string>("Accion")
                        .IsRequired()
                        .HasMaxLength(40)
                        .HasColumnType("nvarchar(40)");

                    b.Property<Guid>("Correlacion")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Entidad")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("nvarchar(60)");

                    b.Property<string>("EntidadId")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<int?>("UsuarioId")
                        .HasColumnType("int");

                    b.HasKey("AuditoriaId");

                    b.HasIndex("UsuarioId");

                    b.ToTable("Auditoria", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Cliente", b =>
                {
                    b.Property<int>("ClienteId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ClienteId"));

                    b.Property<string>("Correo")
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<string>("Documento")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Nombres")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<string>("Telefono")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("ClienteId");

                    b.HasIndex("Documento")
                        .IsUnique()
                        .HasFilter("[Documento] IS NOT NULL");

                    b.ToTable("Cliente", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.DetallePresupuesto", b =>
                {
                    b.Property<int>("DetallePresupuestoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("DetallePresupuestoId"));

                    b.Property<decimal>("Cantidad")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)");

                    b.Property<string>("Concepto")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.Property<decimal>("Precio")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.Property<int>("PresupuestoId")
                        .HasColumnType("int");

                    b.HasKey("DetallePresupuestoId");

                    b.HasIndex("PresupuestoId");

                    b.ToTable("DetallePresupuesto", null, t =>
                        {
                            t.HasCheckConstraint("CK_Detalle_Cantidad", "[Cantidad] > 0");

                            t.HasCheckConstraint("CK_Detalle_Precio", "[Precio] >= 0");
                        });
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Diagnostico", b =>
                {
                    b.Property<int>("DiagnosticoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("DiagnosticoId"));

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<string>("Hallazgo")
                        .IsRequired()
                        .HasMaxLength(2000)
                        .HasColumnType("nvarchar(2000)");

                    b.Property<int>("OrdenId")
                        .HasColumnType("int");

                    b.Property<int>("TecnicoId")
                        .HasColumnType("int");

                    b.HasKey("DiagnosticoId");

                    b.HasIndex("OrdenId");

                    b.HasIndex("TecnicoId");

                    b.ToTable("Diagnostico", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Equipo", b =>
                {
                    b.Property<int>("EquipoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("EquipoId"));

                    b.Property<int>("ClienteId")
                        .HasColumnType("int");

                    b.Property<string>("Marca")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Modelo")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("nvarchar(60)");

                    b.Property<string>("Serie")
                        .HasMaxLength(80)
                        .HasColumnType("nvarchar(80)");

                    b.Property<string>("Tipo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.HasKey("EquipoId");

                    b.HasIndex("ClienteId");

                    b.ToTable("Equipo", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.HistorialEstado", b =>
                {
                    b.Property<int>("HistorialEstadoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("HistorialEstadoId"));

                    b.Property<string>("EstadoAnterior")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("EstadoNuevo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<string>("Motivo")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("OrdenId")
                        .HasColumnType("int");

                    b.Property<int>("UsuarioId")
                        .HasColumnType("int");

                    b.HasKey("HistorialEstadoId");

                    b.HasIndex("OrdenId");

                    b.HasIndex("UsuarioId");

                    b.ToTable("HistorialEstado", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.OrdenServicio", b =>
                {
                    b.Property<int>("OrdenServicioId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("OrdenServicioId"));

                    b.Property<string>("Accesorios")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<string>("ClaveConsultaHash")
                        .IsRequired()
                        .HasMaxLength(64)
                        .HasColumnType("nvarchar(64)");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("Condicion")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<int>("EquipoId")
                        .HasColumnType("int");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<string>("Falla")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<DateTime?>("FechaEntrega")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("FechaIngreso")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("FechaPromesa")
                        .HasColumnType("datetime2");

                    b.Property<Guid>("IdOperacion")
                        .HasColumnType("uniqueidentifier");

                    b.Property<string>("Receptor")
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<int?>("TecnicoId")
                        .HasColumnType("int");

                    b.Property<DateTime>("UltimoCambio")
                        .HasColumnType("datetime2");

                    b.Property<byte[]>("VersionFila")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.HasKey("OrdenServicioId");

                    b.HasIndex("Codigo")
                        .IsUnique();

                    b.HasIndex("EquipoId");

                    b.HasIndex("FechaPromesa");

                    b.HasIndex("IdOperacion")
                        .IsUnique();

                    b.HasIndex("TecnicoId");

                    b.HasIndex("Estado", "FechaIngreso");

                    b.ToTable("OrdenServicio", null, t =>
                        {
                            t.HasCheckConstraint("CK_Orden_Estado", "[Estado] IN (N'Recibido', N'En diagnóstico', N'Esperando aprobación', N'Aprobado', N'Rechazado', N'En reparación', N'En verificación', N'Listo para entrega', N'Entregado')");

                            t.HasCheckConstraint("CK_Orden_Fecha", "[FechaPromesa] >= CONVERT(date, [FechaIngreso])");
                        });
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Pago", b =>
                {
                    b.Property<int>("PagoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("PagoId"));

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<string>("Metodo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<decimal>("Monto")
                        .HasPrecision(12, 2)
                        .HasColumnType("decimal(12,2)");

                    b.Property<int>("OrdenId")
                        .HasColumnType("int");

                    b.Property<string>("Referencia")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("nvarchar(80)");

                    b.Property<int>("UsuarioId")
                        .HasColumnType("int");

                    b.HasKey("PagoId");

                    b.HasIndex("OrdenId");

                    b.HasIndex("Referencia")
                        .IsUnique();

                    b.HasIndex("UsuarioId");

                    b.ToTable("Pago", null, t =>
                        {
                            t.HasCheckConstraint("CK_Pago_Monto", "[Monto] > 0");
                        });
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Presupuesto", b =>
                {
                    b.Property<int>("PresupuestoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("PresupuestoId"));

                    b.Property<string>("Estado")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Evidencia")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime?>("FechaDecision")
                        .HasColumnType("datetime2");

                    b.Property<DateTime>("FechaEmision")
                        .HasColumnType("datetime2");

                    b.Property<string>("Medio")
                        .HasMaxLength(30)
                        .HasColumnType("nvarchar(30)");

                    b.Property<int>("OrdenId")
                        .HasColumnType("int");

                    b.Property<int?>("UsuarioDecisionId")
                        .HasColumnType("int");

                    b.Property<int>("Version")
                        .HasColumnType("int");

                    b.Property<byte[]>("VersionFila")
                        .IsConcurrencyToken()
                        .IsRequired()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType("rowversion");

                    b.Property<bool>("Vigente")
                        .HasColumnType("bit");

                    b.HasKey("PresupuestoId");

                    b.HasIndex("OrdenId")
                        .IsUnique()
                        .HasFilter("[Vigente] = 1");

                    b.HasIndex("UsuarioDecisionId");

                    b.HasIndex("OrdenId", "Version")
                        .IsUnique();

                    b.ToTable("Presupuesto", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Reparacion", b =>
                {
                    b.Property<int>("ReparacionId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ReparacionId"));

                    b.Property<DateTime>("Fecha")
                        .HasColumnType("datetime2");

                    b.Property<int>("OrdenId")
                        .HasColumnType("int");

                    b.Property<string>("Prueba")
                        .HasMaxLength(1000)
                        .HasColumnType("nvarchar(1000)");

                    b.Property<string>("Resultado")
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<int>("TecnicoId")
                        .HasColumnType("int");

                    b.Property<string>("Trabajo")
                        .IsRequired()
                        .HasMaxLength(2000)
                        .HasColumnType("nvarchar(2000)");

                    b.HasKey("ReparacionId");

                    b.HasIndex("OrdenId");

                    b.HasIndex("TecnicoId");

                    b.ToTable("Reparacion", (string)null);
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Usuario", b =>
                {
                    b.Property<int>("UsuarioId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("UsuarioId"));

                    b.Property<bool>("Activo")
                        .HasColumnType("bit");

                    b.Property<string>("Hash")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("nvarchar(120)");

                    b.Property<string>("NombreUsuario")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Rol")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("UsuarioId");

                    b.HasIndex("NombreUsuario")
                        .IsUnique();

                    b.ToTable("Usuario", null, t =>
                        {
                            t.HasCheckConstraint("CK_Usuario_Rol", "[Rol] IN (N'Administrador', N'Recepcionista', N'Técnico')");
                        });
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Auditoria", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "Usuario")
                        .WithMany()
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.DetallePresupuesto", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.Presupuesto", "Presupuesto")
                        .WithMany("Detalles")
                        .HasForeignKey("PresupuestoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Presupuesto");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Diagnostico", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.OrdenServicio", "Orden")
                        .WithMany("Diagnosticos")
                        .HasForeignKey("OrdenId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "Tecnico")
                        .WithMany()
                        .HasForeignKey("TecnicoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Orden");

                    b.Navigation("Tecnico");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Equipo", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.Cliente", "Cliente")
                        .WithMany("Equipos")
                        .HasForeignKey("ClienteId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Cliente");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.HistorialEstado", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.OrdenServicio", "Orden")
                        .WithMany("Historial")
                        .HasForeignKey("OrdenId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "Usuario")
                        .WithMany()
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Orden");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.OrdenServicio", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.Equipo", "Equipo")
                        .WithMany("Ordenes")
                        .HasForeignKey("EquipoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "Tecnico")
                        .WithMany()
                        .HasForeignKey("TecnicoId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("Equipo");

                    b.Navigation("Tecnico");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Pago", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.OrdenServicio", "Orden")
                        .WithMany("Pagos")
                        .HasForeignKey("OrdenId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "Usuario")
                        .WithMany()
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Orden");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Presupuesto", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.OrdenServicio", "Orden")
                        .WithMany("Presupuestos")
                        .HasForeignKey("OrdenId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "UsuarioDecision")
                        .WithMany()
                        .HasForeignKey("UsuarioDecisionId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("Orden");

                    b.Navigation("UsuarioDecision");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Reparacion", b =>
                {
                    b.HasOne("TecnoFix.Dominio.Entidades.OrdenServicio", "Orden")
                        .WithMany("Reparaciones")
                        .HasForeignKey("OrdenId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("TecnoFix.Dominio.Entidades.Usuario", "Tecnico")
                        .WithMany()
                        .HasForeignKey("TecnicoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Orden");

                    b.Navigation("Tecnico");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Cliente", b =>
                {
                    b.Navigation("Equipos");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Equipo", b =>
                {
                    b.Navigation("Ordenes");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.OrdenServicio", b =>
                {
                    b.Navigation("Diagnosticos");

                    b.Navigation("Historial");

                    b.Navigation("Pagos");

                    b.Navigation("Presupuestos");

                    b.Navigation("Reparaciones");
                });

            modelBuilder.Entity("TecnoFix.Dominio.Entidades.Presupuesto", b =>
                {
                    b.Navigation("Detalles");
                });
#pragma warning restore 612, 618
        }
    }
}
