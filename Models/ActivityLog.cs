namespace Effica.Api.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Detalle { get; set; } = string.Empty;
        public int? ActorUserId { get; set; }
        public int? TargetUserId { get; set; }
        public int? GrupoTrabajoId { get; set; }
        public int? TaskId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? ActorCorreo { get; set; }
        public string? ActorRol { get; set; }
        public string? TargetCorreo { get; set; }
        public string? GrupoNombre { get; set; }
        public string? TaskTitulo { get; set; }
        public string? OldEstado { get; set; }
        public string? NewEstado { get; set; }
        public string Resultado { get; set; } = "OK";
    }
}