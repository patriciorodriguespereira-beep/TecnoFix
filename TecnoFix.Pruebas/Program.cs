using TecnoFix.Dominio.Entidades;
using TecnoFix.Dominio.Constantes;

var pruebas = new List<(string Nombre, Action Ejecutar)>
{
    ("La orden comienza en Recibido", () => Igual(Estados.Recibido, Nueva().Estado)),
    ("Asignar técnico inicia diagnóstico", () => { var o=Nueva();o.Asignar(2,DateTime.Today.AddDays(2));Igual(Estados.Diagnostico,o.Estado); }),
    ("La fecha prometida no precede al ingreso", () => Falla(() => Nueva().Asignar(2,DateTime.Today.AddDays(-1)))),
    ("Una orden entregada no puede reasignarse", () => { var o=Nueva();o.Estado=Estados.Entregado;Falla(()=>o.Asignar(2,DateTime.Today)); }),
    ("El presupuesto requiere diagnóstico", () => { var o=Nueva();o.Estado=Estados.Diagnostico;Falla(()=>o.EmitirPresupuesto()); }),
    ("El presupuesto conduce a Esperando aprobación", () => { var o=Nueva();o.Estado=Estados.Diagnostico;o.Diagnosticos.Add(new Diagnostico());o.EmitirPresupuesto();Igual(Estados.Esperando,o.Estado); }),
    ("No se reemite un presupuesto con pagos", () => { var o=Aprobada();o.Diagnosticos.Add(new Diagnostico());o.Pagos.Add(new Pago {Monto=1});Falla(()=>o.EmitirPresupuesto()); }),
    ("Una decisión exige presupuesto vigente", () => { var o=Nueva();o.Estado=Estados.Esperando;Falla(()=>o.Decidir(new Presupuesto {Vigente=false},"Aprobado")); }),
    ("No se decide dos veces un presupuesto", () => { var o=Nueva();o.Estado=Estados.Esperando;var p=new Presupuesto();o.Decidir(p,"Aprobado");Falla(()=>o.Decidir(p,"Rechazado")); }),
    ("La reparación exige aprobación", () => Falla(()=>Nueva().IniciarReparacion())),
    ("Una aprobación permite iniciar reparación", () => {var o=Aprobada();o.IniciarReparacion();Igual(Estados.Reparacion,o.Estado);}),
    ("El trabajo pasa a verificación", () => {var o=Aprobada();o.IniciarReparacion();o.TerminarTrabajo();Igual(Estados.Verificacion,o.Estado);}),
    ("Una prueba fallida vuelve a reparación", () => {var o=Nueva();o.Estado=Estados.Verificacion;o.Verificar(false);Igual(Estados.Reparacion,o.Estado);}),
    ("Una prueba aprobada habilita entrega", () => {var o=Nueva();o.Estado=Estados.Verificacion;o.Verificar(true);Igual(Estados.Listo,o.Estado);}),
    ("No se verifica fuera del estado correspondiente", () => Falla(()=>Nueva().Verificar(true))),
    ("El total del presupuesto es 250 soles", () => Igual(250m,Aprobada().Total)),
    ("El saldo descuenta pagos parciales", () => {var o=Aprobada();o.Pagos.Add(new Pago {Monto=200});Igual(50m,o.Saldo);}),
    ("El pago no puede ser negativo", () => Falla(()=>Aprobada().ValidarPago(-1))),
    ("El pago no puede ser cero", () => Falla(()=>Aprobada().ValidarPago(0))),
    ("El pago no puede superar el saldo", () => Falla(()=>Aprobada().ValidarPago(251))),
    ("No se admiten pagos con más de dos decimales", () => Falla(()=>Aprobada().ValidarPago(1.001m))),
    ("No se admiten pagos después de entregar", () => {var o=Aprobada();o.Estado=Estados.Entregado;Falla(()=>o.ValidarPago(1));}),
    ("La entrega exige saldo cero", () => {var o=Lista();Falla(()=>o.Entregar("Cliente",true));}),
    ("La entrega exige prueba aprobada", () => {var o=Aprobada();o.Estado=Estados.Listo;o.Pagos.Add(new Pago {Monto=250});Falla(()=>o.Entregar("Cliente",true));}),
    ("La entrega exige revisar accesorios", () => {var o=Lista();o.Pagos.Add(new Pago {Monto=250});Falla(()=>o.Entregar("Cliente",false));}),
    ("La entrega identifica al receptor", () => {var o=Lista();o.Pagos.Add(new Pago {Monto=250});Falla(()=>o.Entregar(" ",true));}),
    ("El equipo reparado y pagado puede entregarse", () => {var o=Lista();o.Pagos.Add(new Pago {Monto=250});o.Entregar("Cliente",true);Igual(Estados.Entregado,o.Estado);}),
    ("Un presupuesto rechazado permite devolución", () => {var o=Nueva();o.Estado=Estados.Rechazado;o.Entregar("Cliente",true);Igual(Estados.Entregado,o.Estado);}),
    ("No se entrega dos veces la misma orden", () => {var o=Nueva();o.Estado=Estados.Rechazado;o.Entregar("Cliente",true);Falla(()=>o.Entregar("Cliente",true));}),
    ("Las órdenes entregadas no aparecen vencidas", () => {var o=Nueva();o.Estado=Estados.Entregado;o.FechaPromesa=DateTime.Today.AddDays(-1);Igual(false,o.Vencida);})
};
int fallidas = 0;
foreach (var prueba in pruebas)
{
    try
    {
        prueba.Ejecutar();
        Console.WriteLine("CORRECTO: " + prueba.Nombre);
    }
    catch (Exception e) { fallidas++; Console.WriteLine("FALLO: " + prueba.Nombre + ". " + e.Message); }
}
Console.WriteLine($"{pruebas.Count - fallidas}/{pruebas.Count} pruebas correctas.");
Environment.ExitCode = fallidas == 0 ? 0 : 1;

static OrdenServicio Nueva() => new() { FechaIngreso = DateTime.Now };
static OrdenServicio Aprobada() => new()
{
    Estado = Estados.Aprobado,
    Presupuestos = [new Presupuesto { Estado = "Aprobado", Detalles = [new DetallePresupuesto { Concepto = "SSD", Cantidad = 1, Precio = 180 }, new DetallePresupuesto { Concepto = "Instalación", Cantidad = 1, Precio = 70 }] }]
};
static OrdenServicio Lista()
{
    var o = Aprobada();
    o.Estado = Estados.Listo;
    o.Reparaciones.Add(new Reparacion { Resultado = "Aprobada" });
    return o;
}
static void Igual<T>(T esperado, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(esperado, actual))
        throw new Exception($"Se esperaba {esperado} y se obtuvo {actual}.");
}
static void Falla(Action accion)
{
    try
    {
        accion();
    }
    catch (InvalidOperationException) { return; }
    throw new Exception("Se aceptó una operación que debía rechazarse.");
}
