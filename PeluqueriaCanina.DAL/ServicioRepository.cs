using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using PeluqueriaCanina.BLL.Modelos;

namespace PeluqueriaCanina.DAL
{
    public class ServicioRepository
    {
        // CRUD - Create
        public bool Agregar(Servicio nuevoServicio)
        {
            string query = "INSERT INTO Servicios (NombreServicio, Descripcion, Precio) VALUES (@Nombre, @Descripcion, @Precio)";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", nuevoServicio.NombreServicio);
                        comando.Parameters.AddWithValue("@Descripcion", (object?)nuevoServicio.Descripcion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Precio", nuevoServicio.Precio);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al agregar servicio: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Read (Obtener todos)
        public List<Servicio> ObtenerTodos()
        {
            List<Servicio> servicios = new List<Servicio>();
            string query = "SELECT ServicioID, NombreServicio, Descripcion, Precio FROM Servicios";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return servicios;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Servicio servicio = new Servicio
                                {
                                    Id = reader.GetInt32(0),
                                    NombreServicio = reader.GetString(1),
                                    Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Precio = reader.GetDecimal(3)
                                };
                                servicios.Add(servicio);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener servicios: {ex.Message}");
                }
            }
            return servicios;
        }

        // CRUD - Read (Obtener por ID)  -- CORREGIDO: antes devolvía siempre null
        public Servicio? ObtenerPorId(int id)
        {
            Servicio? servicio = null;
            string query = "SELECT ServicioID, NombreServicio, Descripcion, Precio FROM Servicios WHERE ServicioID = @Id";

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
                                servicio = new Servicio
                                {
                                    Id = reader.GetInt32(0),
                                    NombreServicio = reader.GetString(1),
                                    Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Precio = reader.GetDecimal(3)
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener servicio por ID: {ex.Message}");
                }
            }
            return servicio;
        }

        // CRUD - Update
        public bool Actualizar(Servicio servicio)
        {
            string query = "UPDATE Servicios SET NombreServicio = @Nombre, Descripcion = @Descripcion, Precio = @Precio WHERE ServicioID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", servicio.NombreServicio);
                        comando.Parameters.AddWithValue("@Descripcion", (object?)servicio.Descripcion ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Precio", servicio.Precio);
                        comando.Parameters.AddWithValue("@Id", servicio.Id);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al actualizar servicio: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Delete  
        public bool Eliminar(int id)
        {
            string query = "DELETE FROM Servicios WHERE ServicioID = @Id";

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
                    Console.WriteLine($"Error al eliminar servicio: {ex.Message}");
                    return false;
                }
            }
        }
    }
}
