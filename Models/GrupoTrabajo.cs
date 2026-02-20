using System.Text.Json.Serialization;

namespace Effica.Api.Models
{
    public class GrupoTrabajo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        public int? UsuarioId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public ICollection<UsuarioGrupoTrabajo> Usuarios { get; set; } = new List<UsuarioGrupoTrabajo>();

        [JsonIgnore]
        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }
}