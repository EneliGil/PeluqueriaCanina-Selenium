// Archivo: FacturaRepository.cs

using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using PeluqueriaCanina.BLL.Modelos;

namespace PeluqueriaCanina.DAL
{
    public class FacturaRepository
    {
        // CRUD - Create: Guarda una nueva factura
        public bool Agregar(Factura nuevaFactura)
        {
            string query = "INSERT INTO Facturas (CitaID, FechaEmision, SubTotal, Impuestos, Total) " +
                           "VALUES (@CitaID, @FechaEmision, @SubTotal, @Impuestos, @Total)";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@CitaID", nuevaFactura.CitaID);
                        comando.Parameters.AddWithValue("@FechaEmision", nuevaFactura.FechaEmision);
                        comando.Parameters.AddWithValue("@SubTotal", nuevaFactura.SubTotal);
                        comando.Parameters.AddWithValue("@Impuestos", nuevaFactura.Impuestos);
                        comando.Parameters.AddWithValue("@Total", nuevaFactura.Total);

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al agregar factura: {ex.Message}");
                    return false;
                }
            }
        }

        // CRUD - Read All: Obtiene todas las facturas
        public List<Factura> ObtenerTodos()
        {
            List<Factura> facturas = new List<Factura>();
            // Nota: Se recomienda unir esta consulta con Citas para obtener detalles
            string query = "SELECT FacturaID, CitaID, FechaEmision, SubTotal, Impuestos, Total FROM Facturas ORDER BY FechaEmision DESC";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return facturas;

                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Factura factura = new Factura
                                {
                                    Id = reader.GetInt32(0),
                                    CitaID = reader.GetInt32(1),
                                    FechaEmision = reader.GetDateTime(2),
                                    SubTotal = reader.GetDecimal(3),
                                    Impuestos = reader.GetDecimal(4),
                                    Total = reader.GetDecimal(5)
                                };
                                facturas.Add(factura);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener facturas: {ex.Message}");
                }
            }
            return facturas;
        }

        public bool Eliminar(int id)
        {
            string query = "DELETE FROM Facturas WHERE FacturaID = @Id";

            using (SqlConnection? conexion = ConexionDAL.ObtenerConexion())
            {
                if (conexion == null) return false;
                try
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(query, conexion))
                    {
                        comando.Parameters.AddWithValue("@Id", id);

                        // ExecuteNonQuery devuelve el número de filas afectadas
                        return comando.ExecuteNonQuery() > 0;
                    }
                }
                catch (Exception ex)
                {
                    // Una factura no suele tener dependencias, pero es buena práctica manejar el error
                    Console.WriteLine($"Error al eliminar factura: {ex.Message}");
                    return false;
                }
            }
        }
    }
}