using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Effica.Api.Models
{

    [Table("comentarios")]
    public class Comentario
    {
        [Key]
        public int Id { get; set; }

        public int IdTarea { get; set; }

        [Required]
        public string Texto { get; set; } = "";

        public int AutorId { get; set; }

        [Required, MaxLength(120)]
        public string AutorNombre { get; set; } = "";

        [Required, MaxLength(40)]
        public string AutorRol { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(IdTarea))]
        public Tarea? Tarea { get; set; }

        [ForeignKey(nameof(AutorId))]
        public Usuario? Autor { get; set; }
    }
}