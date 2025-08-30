using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class LibrosModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El título es obligatorio")]
        public string Titulo { get; set; }
        [Required(ErrorMessage = "El género es obligatorio")]
        public string Genero { get; set; }
        [Required(ErrorMessage = "El ISBN es obligatorio")]
        public string ISBN { get; set; }
        [Range(1450, 2100, ErrorMessage = "El año de publicación debe estar entre 1450 y 2025")]
        public int AnioPublicacion { get; set; }
        [Required(ErrorMessage = "El autor es obligatorio")]
        public int AutorId { get; set; }

        [Required(ErrorMessage = "El editorial es obligatorio")]
        public string? Editorial { get; set; }

    }
}
