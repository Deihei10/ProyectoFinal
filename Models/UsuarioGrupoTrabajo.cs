using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Effica.Api.Models
{

    [Table("usuario_grupo_trabajo")]
    public class UsuarioGrupoTrabajo
    {
        [Key]
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        public int GrupoTrabajoId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UsuarioId))]
        public Usuario? Usuario { get; set; }

        [ForeignKey(nameof(GrupoTrabajoId))]
        public GrupoTrabajo? GrupoTrabajo { get; set; }
    }
}