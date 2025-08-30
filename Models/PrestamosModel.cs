using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models
{
    public class PrestamosModel
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaPrestamo { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaCompromiso { get; set; }

        [Required]
        public int UsuarioId { get; set; } 

        [Required]
        public int EjemplarId { get; set; }
        [DataType(DataType.Date)]
        public DateTime? FechaDevolucion { get; set; }
    }
}
