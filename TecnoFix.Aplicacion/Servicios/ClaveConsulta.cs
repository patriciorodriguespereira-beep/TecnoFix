using System.Security.Cryptography;
using System.Text;
namespace TecnoFix.Aplicacion.Servicios;

public static class ClaveConsulta
{
    public static string Crear() => Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    public static string Hash(string clave) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(clave.Trim().ToUpperInvariant())));
    public static bool Verificar(string clave, string hash)
    {
        var actual = Encoding.UTF8.GetBytes(Hash(clave));
        var esperado = Encoding.UTF8.GetBytes(hash);
        return actual.Length == esperado.Length && CryptographicOperations.FixedTimeEquals(actual, esperado);
    }
}
