using Effica.Api.Data;
using Effica.Api.DTOs;
using Effica.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Effica.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly EfficaContext _db;
        public TasksController(EfficaContext db) => _db = db;

        private int GetUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
            return int.TryParse(raw, out var id) ? id : 0;
        }

        private bool IsAdmin() => User.IsInRole("Administrador");

        private static object TaskShape(Tarea t) => new
        {
            id = t.Id,
            grupoTrabajoId = t.GrupoTrabajoId,
            titulo = t.Titulo,
            descripcion = t.Descripcion,
            prioridad = t.Prioridad,
            estado = t.Estado,
            asignadoA = t.AsignadoA,
            fechaInicio = t.FechaInicio,
            fechaLimite = t.FechaLimite,
            fechaFinalizacion = t.FechaFinalizacion,
            createdAt = t.CreatedAt,
            fechaActualizacion = t.FechaActualizacion
        };

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create([FromBody] Tarea dto)
        {
            if (dto == null) return BadRequest(new { message = "Datos inválidos." });
            if (dto.GrupoTrabajoId <= 0) return BadRequest(new { message = "GrupoTrabajoId es obligatorio." });
            if (string.IsNullOrWhiteSpace(dto.Titulo)) return BadRequest(new { message = "Título es obligatorio." });

            var g = await _db.GruposTrabajo.FirstOrDefaultAsync(x => x.Id == dto.GrupoTrabajoId && x.IsActive);
            if (g == null) return NotFound(new { message = "Área no existe." });

            if (dto.AsignadoA.HasValue)
            {
                var existsUser = await _db.Usuarios.AnyAsync(u => u.Id == dto.AsignadoA.Value && u.IsActive);
                if (!existsUser) return BadRequest(new { message = "El usuario asignado no existe o está inactivo." });
            }

            var task = new Tarea
            {
                GrupoTrabajoId = dto.GrupoTrabajoId,
                Titulo = dto.Titulo.Trim(),
                Descripcion = (dto.Descripcion ?? "").Trim(),
                Prioridad = string.IsNullOrWhiteSpace(dto.Prioridad) ? "Media" : dto.Prioridad.Trim(),
                Estado = string.IsNullOrWhiteSpace(dto.Estado) ? "Pendiente" : dto.Estado.Trim(),
                AsignadoA = dto.AsignadoA,
                FechaInicio = dto.FechaInicio,
                FechaLimite = dto.FechaLimite,
                CreatedAt = DateTime.UtcNow,
                FechaActualizacion = DateTime.UtcNow,
                IsDeleted = false
            };

            await _db.Tareas.AddAsync(task);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Tarea creada.", id = task.Id });
        }


        [HttpGet("my")]
        public async Task<IActionResult> MyTasks()
        {
            var userId = GetUserId();
            if (userId <= 0) return Unauthorized();

            var tasks = await _db.Tareas
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.AsignadoA == userId && t.Estado != "Cerrado")
                .OrderByDescending(t => t.FechaActualizacion)
                .Select(t => new
                {
                    id = t.Id,
                    grupoTrabajoId = t.GrupoTrabajoId,
                    titulo = t.Titulo,
                    descripcion = t.Descripcion,
                    prioridad = t.Prioridad,
                    estado = t.Estado,
                    asignadoA = t.AsignadoA,
                    fechaInicio = t.FechaInicio,
                    fechaLimite = t.FechaLimite,
                    fechaFinalizacion = t.FechaFinalizacion,
                    createdAt = t.CreatedAt,
                    fechaActualizacion = t.FechaActualizacion
                })
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetAll()
        {
            var tasks = await _db.Tareas
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.Estado != "Cerrado")
                .OrderByDescending(t => t.FechaActualizacion)
                .Select(t => new
                {
                    id = t.Id,
                    grupoTrabajoId = t.GrupoTrabajoId,
                    titulo = t.Titulo,
                    descripcion = t.Descripcion,
                    prioridad = t.Prioridad,
                    estado = t.Estado,
                    asignadoA = t.AsignadoA,
                    fechaInicio = t.FechaInicio,
                    fechaLimite = t.FechaLimite,
                    fechaFinalizacion = t.FechaFinalizacion,
                    createdAt = t.CreatedAt,
                    fechaActualizacion = t.FechaActualizacion
                })
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpGet("group/{groupId:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetByGroup(int groupId)
        {
            var g = await _db.GruposTrabajo.AsNoTracking().FirstOrDefaultAsync(x => x.Id == groupId && x.IsActive);
            if (g == null) return NotFound(new { message = "Área no existe." });

            var tasks = await _db.Tareas
                .AsNoTracking()
                .Where(t => t.GrupoTrabajoId == groupId && !t.IsDeleted && t.Estado != "Cerrado")
                .OrderByDescending(t => t.FechaActualizacion)
                .Select(t => new
                {
                    id = t.Id,
                    grupoTrabajoId = t.GrupoTrabajoId,
                    titulo = t.Titulo,
                    descripcion = t.Descripcion,
                    prioridad = t.Prioridad,
                    estado = t.Estado,
                    asignadoA = t.AsignadoA,
                    fechaInicio = t.FechaInicio,
                    fechaLimite = t.FechaLimite,
                    fechaFinalizacion = t.FechaFinalizacion,
                    createdAt = t.CreatedAt,
                    fechaActualizacion = t.FechaActualizacion
                })
                .ToListAsync();

            return Ok(tasks);
        }

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> ChangeStatus(int id, [FromBody] ChangeStatusDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Estado))
                return BadRequest(new { message = "Estado es obligatorio." });

            var task = await _db.Tareas.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (task == null) return NotFound(new { message = "Tarea no existe." });

            var isAdmin = IsAdmin();
            var userId = GetUserId();

            if (!isAdmin && task.AsignadoA != userId)
                return Forbid();

            var newStatus = dto.Estado.Trim();

            if (!isAdmin && newStatus.Equals("Cerrado", StringComparison.OrdinalIgnoreCase))
                return BadRequest(new { message = "Solo el administrador puede cerrar definitivamente una tarea." });

            task.Estado = newStatus;
            task.FechaActualizacion = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(new { message = "Estado actualizado." });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            var task = await _db.Tareas.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (task == null) return NotFound(new { message = "Tarea no existe." });

            if (dto.GrupoTrabajoId.HasValue && dto.GrupoTrabajoId.Value > 0)
                task.GrupoTrabajoId = dto.GrupoTrabajoId.Value;

            if (!string.IsNullOrWhiteSpace(dto.Titulo)) task.Titulo = dto.Titulo.Trim();
            if (dto.Descripcion != null) task.Descripcion = dto.Descripcion.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Prioridad)) task.Prioridad = dto.Prioridad.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Estado))
                task.Estado = dto.Estado.Trim();

            if (dto.AsignadoA.HasValue)
            {
                var okUser = await _db.Usuarios.AnyAsync(u => u.Id == dto.AsignadoA.Value && u.IsActive);
                if (!okUser) return BadRequest(new { message = "El usuario asignado no existe o está inactivo." });
            }

            task.AsignadoA = dto.AsignadoA;
            task.FechaInicio = dto.FechaInicio;
            task.FechaLimite = dto.FechaLimite;
            task.FechaActualizacion = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(new { message = "Tarea actualizada." });
        }

        [HttpPut("{id:int}/approve")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ApproveFinalization(int id)
        {
            var task = await _db.Tareas.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (task == null) return NotFound(new { message = "Tarea no existe." });

            task.Estado = "Cerrado";

            task.FechaFinalizacion = DateTime.UtcNow;

            task.FechaActualizacion = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(new { message = "Tarea cerrada definitivamente." });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _db.Tareas.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (task == null) return NotFound(new { message = "Tarea no existe." });

            task.IsDeleted = true;
            task.DeletedAt = DateTime.UtcNow;
            task.FechaActualizacion = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(new { message = "Tarea eliminada." });
        }
    }

    public class ChangeStatusDto
    {
        public string Estado { get; set; } = string.Empty;
    }
}