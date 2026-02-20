using System.Text.Json.Serialization;

namespace Effica.Api.DTOs
{
    public class AdminCreateUserDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = "Colaborador";
        public string Cargo { get; set; } = string.Empty;

        public int? GrupoTrabajoId { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("role")]
        public string? Role { get; set; }
    }
}