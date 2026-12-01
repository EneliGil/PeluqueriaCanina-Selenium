using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using PeluqueriaCanina.BLL.Modelos;

namespace PeluqueriaCanina.DAL
{
    public class MascotaRepository
    {
        // CRUD - Create
        public bool Agregar(Mascota nuevaMascota)
        {
            // Usamos SCOPE_IDENTITY() para obtener el ID generado (opcional, pero útil)
            string query = "INSERT INTO Mascotas (Nombre, Raza, Peso, FechaNacimiento, DuenoID) " +
                           "OUTPUT INSERTED.MascotaID VALUES (@Nombre, @Raza, @Peso, @FechaNacimiento, @DuenoID)";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", nuevaMascota.Nombre);
                        comando.Parameters.AddWithValue("@Raza", nuevaMascota.Raza);
                        comando.Parameters.AddWithValue("@Peso", nuevaMascota.Peso);
                        comando.Parameters.AddWithValue("@FechaNacimiento", nuevaMascota.FechaNacimiento);
                        comando.Parameters.AddWithValue("@DuenoID", nuevaMascota.DuenoID);

                        // En este caso, ejecutamos como NonQuery ya que solo necesitamos saber si se insertó
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al agregar mascota: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Read (Obtener todas las mascotas, incluyendo Dueño)
        public List<Mascota> ObtenerTodos()
        {
            List<Mascota> mascotas = new List<Mascota>();
            string query = @"
                SELECT 
                    m.MascotaID, m.Nombre, m.Raza, m.Peso, m.FechaNacimiento, m.DuenoID, 
                    d.NombreCompleto, d.Telefono
                FROM 
                    Mascotas m
                INNER JOIN 
                    Duenos d ON m.DuenoID = d.DuenoID";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return mascotas;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Mascota mascota = new Mascota
                                {
                                    Id = reader.GetInt32(0),
                                    Nombre = reader.GetString(1),
                                    Raza = reader.GetString(2),
                                    Peso = reader.GetDecimal(3),
                                    FechaNacimiento = reader.GetDateTime(4),
                                    DuenoID = reader.GetInt32(5),
                                    // Datos de navegación para la presentación
                                    Dueno = new Dueno()
                                    {
                                        Id = reader.GetInt32(5),
                                        NombreCompleto = reader.GetString(6),
                                        Telefono = reader.GetString(7),
                                        Email = null // No incluido en el SELECT
                                    }
                                };
                                mascotas.Add(mascota);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener mascotas: {ex.Message}");
                }
            }
            return mascotas;
        }

        // CRUD - Read (Obtener por ID)
        public Mascota? ObtenerPorId(int id)
        {
            Mascota? mascota = null;
            string query = "SELECT MascotaID, Nombre, Raza, Peso, FechaNacimiento, DuenoID FROM Mascotas WHERE MascotaID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return null;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", id);
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                mascota = new Mascota
                                {
                                    Id = reader.GetInt32(0),
                                    Nombre = reader.GetString(1),
                                    Raza = reader.GetString(2),
                                    Peso = reader.GetDecimal(3),
                                    FechaNacimiento = reader.GetDateTime(4),
                                    DuenoID = reader.GetInt32(5)
                                };
                                // NOTA: No cargamos el objeto Dueño en este método por optimización
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener mascota por ID: {ex.Message}");
                }
            }
            return mascota;
        }

        // CRUD - Update
        public bool Actualizar(Mascota mascota)
        {
            string query = "UPDATE Mascotas SET Nombre = @Nombre, Raza = @Raza, Peso = @Peso, FechaNacimiento = @FechaNacimiento, DuenoID = @DuenoID WHERE MascotaID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", mascota.Nombre);
                        comando.Parameters.AddWithValue("@Raza", mascota.Raza);
                        comando.Parameters.AddWithValue("@Peso", mascota.Peso);
                        comando.Parameters.AddWithValue("@FechaNacimiento", mascota.FechaNacimiento);
                        comando.Parameters.AddWithValue("@DuenoID", mascota.DuenoID);
                        comando.Parameters.AddWithValue("@Id", mascota.Id);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al actualizar mascota: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Delete
        public bool Eliminar(int id)
        {
            string query = "DELETE FROM Mascotas WHERE MascotaID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", id);
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    // Si la mascota tiene citas registradas, la BD impedirá la eliminación.
                    Console.WriteLine($"Error al eliminar mascota: {ex.Message}");
                    return false;
                }
            }
        }
    }
}