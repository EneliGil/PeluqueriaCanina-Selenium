using System;

namespace PeluqueriaCanina.BLL.Modelos
{
    public class Servicio : EntidadBase
    {
        public override int Id { get; set; } // ServicioID
        public string NombreServicio { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }

        public Servicio() { }

        public Servicio(int id, string nombreServicio, decimal precio)
        {
            this.Id = id;
            this.NombreServicio = nombreServicio;
            this.Precio = precio;
        }

        public override string ObtenerDetalles()
        {
            return $"Servicio ID: {Id} - Nombre: {NombreServicio} - Precio: {Precio:C}"; // C: formato moneda
        }
    }
}