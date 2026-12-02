using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TecnoFix.Infraestructura.Migrations
{
    public partial class CreacionInicial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cliente",
                columns: table => new
                {
                    ClienteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombres = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Documento = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cliente", x => x.ClienteId);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Hash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.UsuarioId);
                    table.CheckConstraint("CK_Usuario_Rol", "[Rol] IN (N'Administrador', N'Recepcionista', N'Técnico')");
                });

            migrationBuilder.CreateTable(
                name: "Equipo",
                columns: table => new
                {
                    EquipoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Modelo = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Serie = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipo", x => x.EquipoId);
                    table.ForeignKey(
                        name: "FK_Equipo_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "ClienteId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    AuditoriaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: true),
                    Entidad = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    EntidadId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Accion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Correlacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria", x => x.AuditoriaId);
                    table.ForeignKey(
                        name: "FK_Auditoria_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrdenServicio",
                columns: table => new
                {
                    OrdenServicioId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EquipoId = table.Column<int>(type: "int", nullable: false),
                    TecnicoId = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Falla = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Accesorios = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Condicion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaPromesa = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEntrega = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Receptor = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    ClaveConsultaHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IdOperacion = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UltimoCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VersionFila = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenServicio", x => x.OrdenServicioId);
                    table.CheckConstraint("CK_Orden_Estado", "[Estado] IN (N'Recibido', N'En diagnóstico', N'Esperando aprobación', N'Aprobado', N'Rechazado', N'En reparación', N'En verificación', N'Listo para entrega', N'Entregado')");
                    table.CheckConstraint("CK_Orden_Fecha", "[FechaPromesa] >= CONVERT(date, [FechaIngreso])");
                    table.ForeignKey(
                        name: "FK_OrdenServicio_Equipo_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipo",
                        principalColumn: "EquipoId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenServicio_Usuario_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Diagnostico",
                columns: table => new
                {
                    DiagnosticoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenId = table.Column<int>(type: "int", nullable: false),
                    TecnicoId = table.Column<int>(type: "int", nullable: false),
                    Hallazgo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diagnostico", x => x.DiagnosticoId);
                    table.ForeignKey(
                        name: "FK_Diagnostico_OrdenServicio_OrdenId",
                        column: x => x.OrdenId,
                        principalTable: "OrdenServicio",
                        principalColumn: "OrdenServicioId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Diagnostico_Usuario_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialEstado",
                columns: table => new
                {
                    HistorialEstadoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    EstadoAnterior = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EstadoNuevo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialEstado", x => x.HistorialEstadoId);
                    table.ForeignKey(
                        name: "FK_HistorialEstado_OrdenServicio_OrdenId",
                        column: x => x.OrdenId,
                        principalTable: "OrdenServicio",
                        principalColumn: "OrdenServicioId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistorialEstado_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pago",
                columns: table => new
                {
                    PagoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pago", x => x.PagoId);
                    table.CheckConstraint("CK_Pago_Monto", "[Monto] > 0");
                    table.ForeignKey(
                        name: "FK_Pago_OrdenServicio_OrdenId",
                        column: x => x.OrdenId,
                        principalTable: "OrdenServicio",
                        principalColumn: "OrdenServicioId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pago_Usuario_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Presupuesto",
                columns: table => new
                {
                    PresupuestoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenId = table.Column<int>(type: "int", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Vigente = table.Column<bool>(type: "bit", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaDecision = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Medio = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Evidencia = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UsuarioDecisionId = table.Column<int>(type: "int", nullable: true),
                    VersionFila = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Presupuesto", x => x.PresupuestoId);
                    table.ForeignKey(
                        name: "FK_Presupuesto_OrdenServicio_OrdenId",
                        column: x => x.OrdenId,
                        principalTable: "OrdenServicio",
                        principalColumn: "OrdenServicioId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Presupuesto_Usuario_UsuarioDecisionId",
                        column: x => x.UsuarioDecisionId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reparacion",
                columns: table => new
                {
                    ReparacionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrdenId = table.Column<int>(type: "int", nullable: false),
                    TecnicoId = table.Column<int>(type: "int", nullable: false),
                    Trabajo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Prueba = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Resultado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reparacion", x => x.ReparacionId);
                    table.ForeignKey(
                        name: "FK_Reparacion_OrdenServicio_OrdenId",
                        column: x => x.OrdenId,
                        principalTable: "OrdenServicio",
                        principalColumn: "OrdenServicioId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reparacion_Usuario_TecnicoId",
                        column: x => x.TecnicoId,
                        principalTable: "Usuario",
                        principalColumn: "UsuarioId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallePresupuesto",
                columns: table => new
                {
                    DetallePresupuestoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PresupuestoId = table.Column<int>(type: "int", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallePresupuesto", x => x.DetallePresupuestoId);
                    table.CheckConstraint("CK_Detalle_Cantidad", "[Cantidad] > 0");
                    table.CheckConstraint("CK_Detalle_Precio", "[Precio] >= 0");
                    table.ForeignKey(
                        name: "FK_DetallePresupuesto_Presupuesto_PresupuestoId",
                        column: x => x.PresupuestoId,
                        principalTable: "Presupuesto",
                        principalColumn: "PresupuestoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_UsuarioId",
                table: "Auditoria",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Cliente_Documento",
                table: "Cliente",
                column: "Documento",
                unique: true,
                filter: "[Documento] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DetallePresupuesto_PresupuestoId",
                table: "DetallePresupuesto",
                column: "PresupuestoId");

            migrationBuilder.CreateIndex(
                name: "IX_Diagnostico_OrdenId",
                table: "Diagnostico",
                column: "OrdenId");

            migrationBuilder.CreateIndex(
                name: "IX_Diagnostico_TecnicoId",
                table: "Diagnostico",
                column: "TecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipo_ClienteId",
                table: "Equipo",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstado_OrdenId",
                table: "HistorialEstado",
                column: "OrdenId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialEstado_UsuarioId",
                table: "HistorialEstado",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicio_Codigo",
                table: "OrdenServicio",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicio_EquipoId",
                table: "OrdenServicio",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicio_Estado_FechaIngreso",
                table: "OrdenServicio",
                columns: new[] { "Estado", "FechaIngreso" });

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicio_FechaPromesa",
                table: "OrdenServicio",
                column: "FechaPromesa");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicio_IdOperacion",
                table: "OrdenServicio",
                column: "IdOperacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenServicio_TecnicoId",
                table: "OrdenServicio",
                column: "TecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_OrdenId",
                table: "Pago",
                column: "OrdenId");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_Referencia",
                table: "Pago",
                column: "Referencia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pago_UsuarioId",
                table: "Pago",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Presupuesto_OrdenId",
                table: "Presupuesto",
                column: "OrdenId",
                unique: true,
                filter: "[Vigente] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Presupuesto_OrdenId_Version",
                table: "Presupuesto",
                columns: new[] { "OrdenId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Presupuesto_UsuarioDecisionId",
                table: "Presupuesto",
                column: "UsuarioDecisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Reparacion_OrdenId",
                table: "Reparacion",
                column: "OrdenId");

            migrationBuilder.CreateIndex(
                name: "IX_Reparacion_TecnicoId",
                table: "Reparacion",
                column: "TecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_NombreUsuario",
                table: "Usuario",
                column: "NombreUsuario",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DropTable(
                name: "DetallePresupuesto");

            migrationBuilder.DropTable(
                name: "Diagnostico");

            migrationBuilder.DropTable(
                name: "HistorialEstado");

            migrationBuilder.DropTable(
                name: "Pago");

            migrationBuilder.DropTable(
                name: "Reparacion");

            migrationBuilder.DropTable(
                name: "Presupuesto");

            migrationBuilder.DropTable(
                name: "OrdenServicio");

            migrationBuilder.DropTable(
                name: "Equipo");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropTable(
                name: "Cliente");
        }
    }
}
