using Microsoft.EntityFrameworkCore;
using TecnoFix.Aplicacion.Interfaces;
using TecnoFix.Dominio.Constantes;
using TecnoFix.Dominio.Entidades;
namespace TecnoFix.Aplicacion.Servicios;

public class OrdenService
{
    private readonly ITecnoFixDatos db;

    public OrdenService(ITecnoFixDatos db)
    {
        this.db = db;
    }

    public async Task<OrdenServicio> ObtenerAsync(int id, int usuarioId, string rol)
    {
        var orden = await db.Ordenes.Include(o => o.Equipo).ThenInclude(e => e!.Cliente)
            .Include(o => o.Tecnico).Include(o => o.Diagnosticos).ThenInclude(d => d.Tecnico)
            .Include(o => o.Presupuestos).ThenInclude(p => p.Detalles)
            .Include(o => o.Reparaciones).ThenInclude(r => r.Tecnico)
            .Include(o => o.Pagos).Include(o => o.Historial).ThenInclude(h => h.Usuario)
            .AsSplitQuery().SingleOrDefaultAsync(o => o.OrdenServicioId == id);
        if (orden == null)
            throw new KeyNotFoundException("No se encontró la orden.");
        if (rol == Roles.Tecnico && orden.TecnicoId != usuarioId)
        {
            await AuditarAsync(usuarioId, "OrdenServicio", id.ToString(), "Acceso denegado");
            await db.GuardarAsync();
            throw new UnauthorizedAccessException();
        }
        return orden;
    }
    private static void ComprobarVersion(OrdenServicio orden, string version)
    {
        if (Convert.ToBase64String(orden.VersionFila) != version)
            throw new InvalidOperationException("La orden cambió en otra sesión. Recargue antes de guardar.");
    }
    private void Registrar(OrdenServicio orden, int usuarioId, string anterior, string motivo)
    {
        orden.UltimoCambio = DateTime.Now;
        orden.Historial.Add(new HistorialEstado { UsuarioId = usuarioId, EstadoAnterior = anterior, EstadoNuevo = orden.Estado, Motivo = motivo });
        db.Auditorias.Add(new Auditoria { UsuarioId = usuarioId, Entidad = "OrdenServicio", EntidadId = orden.OrdenServicioId.ToString(), Accion = motivo.Length > 40 ? motivo[..40] : motivo });
    }
    public Task AuditarAsync(int? usuarioId, string entidad, string id, string accion)
    {
        db.Auditorias.Add(new Auditoria { UsuarioId = usuarioId, Entidad = entidad, EntidadId = id, Accion = accion });
        return Task.CompletedTask;
    }
    public async Task<(int Id, string? Clave)> RecibirAsync(int clienteId, int? equipoId, Equipo nuevoEquipo, string falla, string accesorios, string condicion, DateTime fechaPromesa, Guid operacion, int usuarioId)
    {
        var repetida = await db.Ordenes.AsNoTracking().SingleOrDefaultAsync(o => o.IdOperacion == operacion);
        if (repetida != null)
            return (repetida.OrdenServicioId, null);
        if (operacion == Guid.Empty)
            throw new InvalidOperationException("La recepción no tiene un identificador válido.");
        if (!await db.Clientes.AnyAsync(c => c.ClienteId == clienteId))
            throw new InvalidOperationException("Seleccione un cliente registrado.");
        if (fechaPromesa.Date < DateTime.Today)
            throw new InvalidOperationException("La fecha prometida no puede ser anterior al ingreso.");
        await using var tx = await db.IniciarTransaccionAsync();
        Equipo equipo;
        if (equipoId.HasValue)
        {
            equipo = await db.Equipos.SingleOrDefaultAsync(e => e.EquipoId == equipoId && e.ClienteId == clienteId)
                ?? throw new InvalidOperationException("El equipo seleccionado no pertenece al cliente.");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(nuevoEquipo.Tipo) || string.IsNullOrWhiteSpace(nuevoEquipo.Marca) || string.IsNullOrWhiteSpace(nuevoEquipo.Modelo))
                throw new InvalidOperationException("Complete tipo, marca y modelo del equipo.");
            equipo = nuevoEquipo;
            equipo.ClienteId = clienteId;
        }
        var clave = ClaveConsulta.Crear();
        var orden = new OrdenServicio
        {
            Equipo = equipo,
            Codigo = "TF-" + DateTime.Now.ToString("yyyy") + "-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            Falla = falla.Trim(),
            Accesorios = accesorios.Trim(),
            Condicion = condicion.Trim(),
            FechaPromesa = fechaPromesa.Date,
            IdOperacion = operacion,
            ClaveConsultaHash = ClaveConsulta.Hash(clave)
        };
        if (orden.Falla.Length == 0 || orden.Accesorios.Length == 0 || orden.Condicion.Length == 0)
            throw new InvalidOperationException("Complete falla, accesorios y condición física.");
        db.Ordenes.Add(orden);
        orden.Historial.Add(new HistorialEstado { UsuarioId = usuarioId, EstadoNuevo = Estados.Recibido, Motivo = "Recepción del equipo" });
        await db.GuardarAsync();
        await AuditarAsync(usuarioId, "OrdenServicio", orden.OrdenServicioId.ToString(), "Recepción del equipo");
        await db.GuardarAsync();
        await tx.CommitAsync();
        return (orden.OrdenServicioId, clave);
    }
    public async Task AsignarAsync(int id, string version, int tecnicoId, DateTime fecha, string motivo, int usuarioId)
    {
        var orden = await ObtenerAsync(id, usuarioId, Roles.Administrador);
        ComprobarVersion(orden, version);
        if (!await db.Usuarios.AnyAsync(u => u.UsuarioId == tecnicoId && u.Rol == Roles.Tecnico && u.Activo))
            throw new InvalidOperationException("Seleccione un técnico activo.");
        if (string.IsNullOrWhiteSpace(motivo))
            throw new InvalidOperationException("Indique el motivo de la asignación o cambio de fecha.");
        string anterior = orden.Estado;
        var previo = orden.TecnicoId;
        orden.Asignar(tecnicoId, fecha);
        Registrar(orden, usuarioId, anterior, $"Técnico {previo?.ToString() ?? "sin asignar"} → {tecnicoId}. Fecha {fecha:dd/MM/yyyy}. {motivo.Trim()}");
        await db.GuardarAsync();
    }
    public async Task DiagnosticarAsync(int id, string version, string hallazgo, int usuarioId)
    {
        var orden = await ObtenerAsync(id, usuarioId, Roles.Tecnico);
        ComprobarVersion(orden, version);
        if (orden.Estado != Estados.Diagnostico)
            throw new InvalidOperationException("La orden debe estar en diagnóstico.");
        if (string.IsNullOrWhiteSpace(hallazgo))
            throw new InvalidOperationException("Ingrese el hallazgo del diagnóstico.");
        orden.Diagnosticos.Add(new Diagnostico { TecnicoId = usuarioId, Hallazgo = hallazgo.Trim() });
        Registrar(orden, usuarioId, orden.Estado, "Registro de diagnóstico");
        await db.GuardarAsync();
    }
    public async Task PresupuestarAsync(int id, string version, List<DetallePresupuesto> detalles, int usuarioId)
    {
        if (detalles.Count == 0 || detalles.Any(d => string.IsNullOrWhiteSpace(d.Concepto) || d.Concepto.Length > 200 || d.Cantidad <= 0 || d.Precio < 0 || decimal.Round(d.Cantidad, 2) != d.Cantidad || decimal.Round(d.Precio, 2) != d.Precio))
            throw new InvalidOperationException("Ingrese al menos un concepto con cantidad positiva y precio válido de hasta dos decimales.");
        await using var tx = await db.IniciarTransaccionAsync();
        var orden = await ObtenerAsync(id, usuarioId, Roles.Recepcionista);
        ComprobarVersion(orden, version);
        string anterior = orden.Estado;
        orden.EmitirPresupuesto();
        var vigente = orden.PresupuestoVigente;
        if (vigente != null)
            vigente.Vigente = false;
        await db.GuardarAsync();
        var presupuesto = new Presupuesto { Version = orden.Presupuestos.Select(p => p.Version).DefaultIfEmpty(0).Max() + 1, Detalles = detalles };
        orden.Presupuestos.Add(presupuesto);
        Registrar(orden, usuarioId, anterior, "Emisión de presupuesto v" + presupuesto.Version);
        await db.GuardarAsync();
        await tx.CommitAsync();
    }
    public async Task DecidirAsync(int id, string version, int presupuestoId, string versionPresupuesto, string decision, string medio, string evidencia, int usuarioId)
    {
        await using var tx = await db.IniciarTransaccionAsync();
        var orden = await ObtenerAsync(id, usuarioId, Roles.Recepcionista);
        ComprobarVersion(orden, version);
        var presupuesto = orden.Presupuestos.SingleOrDefault(p => p.PresupuestoId == presupuestoId && p.Vigente)
            ?? throw new InvalidOperationException("El presupuesto ya no está vigente.");
        if (Convert.ToBase64String(presupuesto.VersionFila) != versionPresupuesto)
            throw new InvalidOperationException("El presupuesto cambió. Recargue la orden.");
        if (string.IsNullOrWhiteSpace(medio) || string.IsNullOrWhiteSpace(evidencia))
            throw new InvalidOperationException("Registre el medio y la evidencia de la decisión del cliente.");
        string anterior = orden.Estado;
        orden.Decidir(presupuesto, decision);
        presupuesto.Medio = medio.Trim();
        presupuesto.Evidencia = evidencia.Trim();
        presupuesto.FechaDecision = DateTime.Now;
        presupuesto.UsuarioDecisionId = usuarioId;
        Registrar(orden, usuarioId, anterior, "Decisión " + decision + " de presupuesto v" + presupuesto.Version);
        await db.GuardarAsync();
        await tx.CommitAsync();
    }
    public async Task IniciarAsync(int id, string version, int usuarioId)
    {
        var orden = await ObtenerAsync(id, usuarioId, Roles.Tecnico);
        ComprobarVersion(orden, version);
        string anterior = orden.Estado;
        try
        {
            orden.IniciarReparacion();
        }
        catch (InvalidOperationException)
        {
            await AuditarAsync(usuarioId, "OrdenServicio", id.ToString(), "Inicio de reparación rechazado");
            await db.GuardarAsync();
            throw;
        }
        Registrar(orden, usuarioId, anterior, "Inicio de reparación");
        await db.GuardarAsync();
    }
    public async Task TrabajoAsync(int id, string version, string trabajo, int usuarioId)
    {
        var orden = await ObtenerAsync(id, usuarioId, Roles.Tecnico);
        ComprobarVersion(orden, version);
        if (string.IsNullOrWhiteSpace(trabajo))
            throw new InvalidOperationException("Describa el trabajo realizado.");
        string anterior = orden.Estado;
        orden.TerminarTrabajo();
        orden.Reparaciones.Add(new Reparacion { TecnicoId = usuarioId, Trabajo = trabajo.Trim() });
        Registrar(orden, usuarioId, anterior, "Trabajo enviado a verificación");
        await db.GuardarAsync();
    }
    public async Task VerificarAsync(int id, string version, string prueba, bool aprobada, int usuarioId)
    {
        var orden = await ObtenerAsync(id, usuarioId, Roles.Tecnico);
        ComprobarVersion(orden, version);
        if (string.IsNullOrWhiteSpace(prueba))
            throw new InvalidOperationException("Describa la prueba técnica.");
        var trabajo = orden.Reparaciones.OrderByDescending(r => r.ReparacionId).FirstOrDefault() ?? throw new InvalidOperationException("Registre el trabajo antes de verificar.");
        string anterior = orden.Estado;
        orden.Verificar(aprobada);
        trabajo.Prueba = prueba.Trim();
        trabajo.Resultado = aprobada ? "Aprobada" : "Fallida";
        Registrar(orden, usuarioId, anterior, "Verificación " + trabajo.Resultado);
        await db.GuardarAsync();
    }
    public async Task PagarAsync(int id, string version, decimal monto, string metodo, string referencia, int usuarioId)
    {
        await using var tx = await db.IniciarTransaccionAsync();
        var orden = await ObtenerAsync(id, usuarioId, Roles.Recepcionista);
        ComprobarVersion(orden, version);
        orden.ValidarPago(monto);
        if (string.IsNullOrWhiteSpace(metodo) || string.IsNullOrWhiteSpace(referencia))
            throw new InvalidOperationException("Ingrese medio y referencia de pago.");
        referencia = referencia.Trim();
        if (await db.Pagos.AnyAsync(p => p.Referencia == referencia))
            throw new InvalidOperationException("La referencia del pago ya está registrada.");
        orden.Pagos.Add(new Pago { UsuarioId = usuarioId, Monto = monto, Metodo = metodo.Trim(), Referencia = referencia });
        Registrar(orden, usuarioId, orden.Estado, "Registro de pago");
        await db.GuardarAsync();
        await tx.CommitAsync();
    }
    public async Task EntregarAsync(int id, string version, string receptor, bool accesorios, int usuarioId)
    {
        await using var tx = await db.IniciarTransaccionAsync();
        var orden = await ObtenerAsync(id, usuarioId, Roles.Recepcionista);
        ComprobarVersion(orden, version);
        string anterior = orden.Estado;
        orden.Entregar(receptor, accesorios);
        Registrar(orden, usuarioId, anterior, anterior == Estados.Rechazado ? "Devolución sin reparación" : "Entrega de equipo reparado");
        await db.GuardarAsync();
        await tx.CommitAsync();
    }
    public async Task<string> RenovarClaveAsync(int id, string version, int usuarioId)
    {
        var orden = await ObtenerAsync(id, usuarioId, Roles.Recepcionista);
        ComprobarVersion(orden, version);
        var clave = ClaveConsulta.Crear();
        orden.ClaveConsultaHash = ClaveConsulta.Hash(clave);
        Registrar(orden, usuarioId, orden.Estado, "Renovación de clave de consulta");
        await db.GuardarAsync();
        return clave;
    }
}
