using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace PeluqueriaCanina.DAL
{
    // NUEVO: validación de usuarios para el login
    public class UsuarioRepository
    {
        public static string CalcularHash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes); // 64 caracteres en mayúscula
        }

        public bool Validar(string usuario, string password)
        {
            string query = "SELECT COUNT(1) FROM Usuarios WHERE NombreUsuario = @U AND PasswordHash = @P";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@U", usuario);
                        comando.Parameters.AddWithValue("@P", CalcularHash(password));
                        return Convert.ToInt32(comando.ExecuteScalar()) > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al validar usuario: {ex.Message}");
                    return false;
                }
            }
        }
    }
}
