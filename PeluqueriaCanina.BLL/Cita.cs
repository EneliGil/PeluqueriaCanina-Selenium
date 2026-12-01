using System;

namespace PeluqueriaCanina.BLL.Modelos
{
    public class Cita : EntidadBase
    {
        public override int Id { get; set; } // CitaID
        public int MascotaID { get; set; }
        public int ServicioID { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; } // Programada, Completada, Cancelada
        public string Notas { get; set; }

        // Opcionales para facilitar la presentación
        public Mascota Mascota { get; set; }
        public Servicio Servicio { get; set; }

        public Cita() { }

        public override string ObtenerDetalles()
        {
            return $"Cita ID: {Id} - Fecha/Hora: {FechaHora:g} - Estado: {Estado}";
        }
    }
}