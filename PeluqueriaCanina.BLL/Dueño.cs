using System;

namespace PeluqueriaCanina.BLL.Modelos
{
    public class Dueno : EntidadBase
    {
        // Implementación de la propiedad abstracta
        public override int Id { get; set; }

        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public Dueno()
        {
            // Inicialización por defecto
            this.Id = 0;
            this.NombreCompleto = "N/A";
        }

        public Dueno(int id, string nombre, string telefono, string email)
        {
            this.Id = id;
            this.NombreCompleto = nombre;
            this.Telefono = telefono;
            this.Email = email;
        }

        public override string ObtenerDetalles()
        {
            return $"Dueño ID: {Id} - Nombre: {NombreCompleto} - Teléfono: {Telefono}";
        }

        // Sobrecarga de método: para obtener detalles con opción de incluir Email
        public string ObtenerDetalles(bool incluirEmail)
        {
            string detalles = ObtenerDetalles();
            if (incluirEmail && !string.IsNullOrEmpty(Email))
            {
                detalles += $" - Email: {Email}";
            }
            return detalles;
        }
    }
}