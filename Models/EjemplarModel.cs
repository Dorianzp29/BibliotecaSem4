using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class EjemplarModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="El código único es obligatorio")]
        public string CodigoUnico { get; set; }
        [Required(ErrorMessage = "La ubicación es obligatoria")]
        public string Ubicacion { get; set; } 
        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Estado { get; set; }
        [Required(ErrorMessage = "El libro es obligatorio")]
        [DataType(DataType.Date)]   
        public DateTime? FechaIngreso { get; set; }
        public int LibroId { get; set; }
    }
}
