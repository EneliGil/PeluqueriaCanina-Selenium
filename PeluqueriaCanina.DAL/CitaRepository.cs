using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using PeluqueriaCanina.BLL.Modelos;

namespace PeluqueriaCanina.DAL
{
    public class CitaRepository
    {
        // CRUD - Create
        public bool Agregar(Cita nuevaCita)
        {
            string query = "INSERT INTO Citas (MascotaID, ServicioID, FechaHora, Estado, Notas) VALUES (@MascotaID, @ServicioID, @FechaHora, @Estado, @Notas)";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@MascotaID", nuevaCita.MascotaID);
                        comando.Parameters.AddWithValue("@ServicioID", nuevaCita.ServicioID);
                        comando.Parameters.AddWithValue("@FechaHora", nuevaCita.FechaHora);
                        comando.Parameters.AddWithValue("@Estado", nuevaCita.Estado);
                        comando.Parameters.AddWithValue("@Notas", (object?)nuevaCita.Notas ?? DBNull.Value);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al agregar cita: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Read (Obtener todas las citas con detalles de Mascota y Servicio)
        public List<Cita> ObtenerTodos()
        {
            List<Cita> citas = new List<Cita>();
            string query = @"
                SELECT 
                    c.CitaID, c.FechaHora, c.Estado, c.Notas, c.MascotaID, c.ServicioID,
                    m.Nombre AS MascotaNombre, s.NombreServicio
                FROM 
                    Citas c
                INNER JOIN 
                    Mascotas m ON c.MascotaID = m.MascotaID
                INNER JOIN
                    Servicios s ON c.ServicioID = s.ServicioID
                ORDER BY c.FechaHora DESC";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return citas;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Cita cita = new Cita
                                {
                                    Id = reader.GetInt32(0),
                                    FechaHora = reader.GetDateTime(1),
                                    Estado = reader.GetString(2),
                                    Notas = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    MascotaID = reader.GetInt32(4),
                                    ServicioID = reader.GetInt32(5),
                                    // Datos de navegación para la presentación
                                    Mascota = new Mascota { Nombre = reader.GetString(6), Id = reader.GetInt32(4) },
                                    Servicio = new Servicio { NombreServicio = reader.GetString(7), Id = reader.GetInt32(5) }
                                };
                                citas.Add(cita);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener citas: {ex.Message}");
                }
            }
            return citas;
        }

        // CRUD - Read (Obtener por ID)
        public Cita? ObtenerPorId(int id)
        {
            Cita? cita = null;
            string query = "SELECT CitaID, FechaHora, Estado, Notas, MascotaID, ServicioID FROM Citas WHERE CitaID = @Id";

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
                                cita = new Cita
                                {
                                    Id = reader.GetInt32(0),
                                    FechaHora = reader.GetDateTime(1),
                                    Estado = reader.GetString(2),
                                    Notas = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    MascotaID = reader.GetInt32(4),
                                    ServicioID = reader.GetInt32(5)
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener cita por ID: {ex.Message}");
                }
            }
            return cita;
        }

        // CRUD - Update
        public bool Actualizar(Cita cita)
        {
            string query = "UPDATE Citas SET MascotaID = @MascotaID, ServicioID = @ServicioID, FechaHora = @FechaHora, Estado = @Estado, Notas = @Notas WHERE CitaID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@MascotaID", cita.MascotaID);
                        comando.Parameters.AddWithValue("@ServicioID", cita.ServicioID);
                        comando.Parameters.AddWithValue("@FechaHora", cita.FechaHora);
                        comando.Parameters.AddWithValue("@Estado", cita.Estado);
                        comando.Parameters.AddWithValue("@Notas", (object?)cita.Notas ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Id", cita.Id);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al actualizar cita: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Delete
        public bool Eliminar(int id)
        {
            string query = "DELETE FROM Citas WHERE CitaID = @Id";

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
                    Console.WriteLine($"Error al eliminar cita: {ex.Message}");
                    return false;
                }
            }
        }
    }
}