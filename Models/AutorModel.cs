using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class AutorModel
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Nacionalidad { get; set; }
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [StringLength(20)]
        public string? Telefono { get; set; }

    }
}
