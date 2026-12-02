namespace TecnoFix.Dominio.Constantes;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Recepcionista = "Recepcionista";
    public const string Tecnico = "Técnico";
    public static readonly string[] Todos = [Administrador, Recepcionista, Tecnico];
}
