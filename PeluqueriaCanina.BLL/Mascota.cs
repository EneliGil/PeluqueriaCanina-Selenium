using System;

namespace PeluqueriaCanina.BLL.Modelos
{
    public class Mascota : EntidadBase
    {
        public override int Id { get; set; } // MascotaID

        public string Nombre { get; set; }
        public string Raza { get; set; }
        public decimal Peso { get; set; }
        public DateTime FechaNacimiento { get; set; }

        // Relación con el Dueño
        public int DuenoID { get; set; }
        public Dueno Dueno { get; set; } // Para tener el objeto Dueño asociado

        public Mascota() { }

        public Mascota(int id, string nombre, string raza, decimal peso, DateTime fechaNacimiento, int duenoID)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Raza = raza;
            this.Peso = peso;
            this.FechaNacimiento = fechaNacimiento;
            this.DuenoID = duenoID;
        }

        public override string ObtenerDetalles()
        {
            int edad = DateTime.Now.Year - FechaNacimiento.Year;
            if (DateTime.Now < FechaNacimiento.AddYears(edad)) edad--;

            return $"Mascota ID: {Id} - Nombre: {Nombre} - Raza: {Raza} - Edad: {edad} años";
        }
    }
}