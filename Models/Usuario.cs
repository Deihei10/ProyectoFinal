using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Effica.Api.Models
{
    [Table("usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Nombre { get; set; } = "";

        [Required, MaxLength(180)]
        public string Correo { get; set; } = "";

        [Required, MaxLength(255)]
        public string Contrasena { get; set; } = "";

        [Required, MaxLength(40)]
        public string Rol { get; set; } = "Colaborador";

        [Required, MaxLength(120)]
        public string Cargo { get; set; } = "";

        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;
        public DateTime? PasswordChangedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore] public ICollection<GrupoTrabajo> GruposCreados { get; set; } = new List<GrupoTrabajo>();
        [JsonIgnore] public ICollection<UsuarioGrupoTrabajo> UsuarioGruposTrabajo { get; set; } = new List<UsuarioGrupoTrabajo>();
        [JsonIgnore] public ICollection<Tarea> TareasCreadas { get; set; } = new List<Tarea>();
        [JsonIgnore] public ICollection<Tarea> TareasAsignadas { get; set; } = new List<Tarea>();
    }
}