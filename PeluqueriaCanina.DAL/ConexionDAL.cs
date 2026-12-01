using System;
using Microsoft.Data.SqlClient;
namespace PeluqueriaCanina.DAL
{
    // Clase para manejar la conexión a la base de datos
    public static class ConexionDAL
    {
        private const string CadenaConexion =
            "Data Source=LAPTOP-BLHDVFUM;Initial Catalog=PeluqueriaCaninaDataBase;Integrated Security=True;TrustServerCertificate=True;";

        // Agregamos '?' para indicar que el método PUEDE devolver null
        public static SqlConnection? ObtenerConexion()
        {
            try
            {
                SqlConnection conexion = new SqlConnection(CadenaConexion);
                return conexion;
            }
            catch (Exception ex)
            {
                // Muestra un mensaje de error si la conexión falla (solo para depuración)
                Console.WriteLine($"Error al obtener la conexión: {ex.Message}");
                return null; // El compilador ya no genera la advertencia aquí
            }
        }
    }
}