using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using PeluqueriaCanina.BLL.Modelos;

namespace PeluqueriaCanina.DAL
{
    public class DuenoRepository
    {
        // Método para obtener todos los dueños (CRUD - Read All)
        public List<Dueno> ObtenerTodos()
        {
            List<Dueno> duenos = new List<Dueno>();
            string query = "SELECT DuenoID, NombreCompleto, Telefono, Email FROM Duenos";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return duenos;

                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Dueno dueno = new Dueno
                                {
                                    Id = reader.GetInt32(0),
                                    NombreCompleto = reader.GetString(1),
                                    Telefono = reader.GetString(2),
                                    Email = reader.IsDBNull(3) ? null : reader.GetString(3)
                                };
                                duenos.Add(dueno);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener dueños: {ex.Message}");
                }
            }
            return duenos;
        }

        // Método para agregar un nuevo dueño (CRUD - Create)
        public bool Agregar(Dueno nuevoDueno)
        {
            string query = "INSERT INTO Duenos (NombreCompleto, Telefono, Email) VALUES (@Nombre, @Telefono, @Email)";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;

                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", nuevoDueno.NombreCompleto);
                        comando.Parameters.AddWithValue("@Telefono", nuevoDueno.Telefono);
                        comando.Parameters.AddWithValue("@Email", (object?)nuevoDueno.Email ?? DBNull.Value);

                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al agregar dueño: {ex.Message}");
                    return false;
                }
            }
        }



        // CRUD - Read (Obtener por ID)
        public Dueno? ObtenerPorId(int id)
        {
            Dueno? dueno = null;
            string query = "SELECT DuenoID, NombreCompleto, Telefono, Email FROM Duenos WHERE DuenoID = @Id";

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
                                dueno = new Dueno
                                {
                                    Id = reader.GetInt32(0),
                                    NombreCompleto = reader.GetString(1),
                                    Telefono = reader.GetString(2),
                                    // Usamos '?' en Dueno? para permitir que sea nulo si no se encuentra
                                    Email = reader.IsDBNull(3) ? null : reader.GetString(3)
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener dueño por ID: {ex.Message}");
                }
            }
            return dueno;
        }

        // CRUD - Update
        public bool Actualizar(Dueno dueno)
        {
            string query = "UPDATE Duenos SET NombreCompleto = @Nombre, Telefono = @Telefono, Email = @Email WHERE DuenoID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;

                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Nombre", dueno.NombreCompleto);
                        comando.Parameters.AddWithValue("@Telefono", dueno.Telefono);
                        comando.Parameters.AddWithValue("@Email", (object?)dueno.Email ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Id", dueno.Id);

                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al actualizar dueño: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Delete
        public bool Eliminar(int id)
        {
            string query = "DELETE FROM Duenos WHERE DuenoID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;

                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", id);

                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    // IMPORTANTE: Si un dueño tiene mascotas asociadas, SQL Server puede lanzar un error
                    // de restricción de clave foránea. Esto debe manejarse en la lógica de negocio.
                    Console.WriteLine($"Error al eliminar dueño: {ex.Message}");
                    return false;
                }
            }
        }
    }
}