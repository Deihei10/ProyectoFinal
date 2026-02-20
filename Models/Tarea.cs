using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Effica.Api.Models
{
    public class Tarea
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        public string Prioridad { get; set; } = "Media";
        public string Estado { get; set; } = "Asignado";

        public int GrupoTrabajoId { get; set; }

        [JsonIgnore]
        public GrupoTrabajo? GrupoTrabajo { get; set; }

        public int? AsignadoA { get; set; }

        [JsonIgnore]
        public Usuario? UsuarioAsignado { get; set; }

        public int? CreadoPor { get; set; }

        [JsonIgnore]
        public Usuario? UsuarioCreador { get; set; }

        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaLimite { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime FechaActualizacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaFinalizacion { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        [JsonIgnore]
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();

        [NotMapped]
        public DateTime CreatedAt
        {
            get => FechaCreacion;
            set => FechaCreacion = value;
        }
    }
}