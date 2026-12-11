using System.Security.Cryptography;
using System.Text;

namespace HotelVistaReal.Negocio
{
    // Protección de contraseñas: nunca se guardan en texto plano, solo su hash SHA-256
    public static class Seguridad
    {
        public static string CalcularHash(string texto)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
