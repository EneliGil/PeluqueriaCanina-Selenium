using System.ComponentModel.DataAnnotations;

namespace PeluqueriaCanina.Web.Models
{
    public class DuenoVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = "";

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(15, ErrorMessage = "El teléfono no puede exceder 15 caracteres.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = "";

        [EmailAddress(ErrorMessage = "El email no es válido.")]
        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres.")]
        public string? Email { get; set; }
    }
}
