namespace Effica.Api.DTOs
{
    public class UpdateTaskDto
    {
        public int? GrupoTrabajoId { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public string? Prioridad { get; set; }
        public string? Estado { get; set; }
        public int? AsignadoA { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaLimite { get; set; }
    }
}