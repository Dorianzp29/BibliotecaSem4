using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Los nombres es obligatorio")]
        public string Nombres { get; set; }
        [Required(ErrorMessage = "Los apellidos es obligatorio")]
        public string Apellidos { get; set; }

        [Required, EmailAddress(ErrorMessage ="Ingrese un email válido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }
        [StringLength(120)]
        public string? Direccion { get; set; }
    }
}
