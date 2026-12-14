using System.Security.Cryptography;
using System.Text;

namespace TiendaMantequillaVainilla.Database
{
    public class Seguridad
    {
        // Las contraseñas no se guardan en claro: se guarda su hash SHA-256 en hexadecimal
        public static string Hash(string texto)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(texto));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
