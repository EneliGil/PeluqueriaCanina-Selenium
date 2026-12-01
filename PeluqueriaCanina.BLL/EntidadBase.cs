using System;

namespace PeluqueriaCanina.BLL.Modelos
{
    // Clase abstracta para definir una estructura base para todas las entidades
    public abstract class EntidadBase
    {
        // Propiedad que debe ser implementada en las clases derivadas
        public abstract int Id { get; set; }

        // Método abstracto que debe ser implementado para mostrar detalles
        public abstract string ObtenerDetalles();
    }
}