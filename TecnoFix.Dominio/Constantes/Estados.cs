namespace TecnoFix.Dominio.Constantes;

public static class Estados
{
    public const string Recibido = "Recibido";
    public const string Diagnostico = "En diagnóstico";
    public const string Esperando = "Esperando aprobación";
    public const string Aprobado = "Aprobado";
    public const string Rechazado = "Rechazado";
    public const string Reparacion = "En reparación";
    public const string Verificacion = "En verificación";
    public const string Listo = "Listo para entrega";
    public const string Entregado = "Entregado";
    public static readonly string[] Todos = [Recibido, Diagnostico, Esperando, Aprobado, Rechazado, Reparacion, Verificacion, Listo, Entregado];
}
