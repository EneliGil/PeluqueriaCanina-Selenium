// Archivo: Factura.cs

using System;

namespace PeluqueriaCanina.BLL.Modelos
{
    // Clase que representa el documento de facturación
    public class Factura : EntidadBase
    {
        // Propiedades de la factura, heredando el Id de EntidadBase
        public override int Id { get; set; } // FacturaID

        public int CitaID { get; set; } // Clave foránea a la Cita que se factura
        public DateTime FechaEmision { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }

        // Propiedades opcionales para facilitar la presentación
        public Cita CitaAsociada { get; set; }

        // Constructor por defecto
        public Factura() { }

        // Constructor completo para inicializar el objeto
        public Factura(int id, int citaID, DateTime fechaEmision, decimal subTotal, decimal impuestos, decimal total)
        {
            this.Id = id;
            this.CitaID = citaID;
            this.FechaEmision = fechaEmision;
            this.SubTotal = subTotal;
            this.Impuestos = impuestos;
            this.Total = total;
        }

        public override string ObtenerDetalles()
        {
            return $"Factura ID: {Id} | Cita ID: {CitaID} | Emitida: {FechaEmision:g} | Total: {Total:C}";
        }
    }
}