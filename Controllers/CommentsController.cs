using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Effica.Api.Data;
using Effica.Api.DTOs;
using Effica.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Effica.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly EfficaContext _context;

        public CommentsController(EfficaContext context)
        {
            _context = context;
        }

        [HttpGet("task/{taskId:int}")]
        public async Task<IActionResult> GetByTask(int taskId)
        {
            var exists = await _context.Tareas.AnyAsync(t => t.Id == taskId && !t.IsDeleted);
            if (!exists)
                return NotFound(new { message = "La tarea no existe o fue eliminada." });

            var comments = await _context.Comentarios
                .Where(c => c.IdTarea == taskId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new
                {
                    c.Id,
                    c.IdTarea,
                    c.Texto,
                    c.AutorId,
                    c.AutorNombre,
                    c.AutorRol,
                    c.CreatedAt
                })
                .ToListAsync();

            return Ok(comments);
        }

        [HttpPost("task/{taskId:int}")]
        public async Task<IActionResult> AddComment(int taskId, [FromBody] AddCommentDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest(new { message = "Body inválido (DTO vacío)." });

                var textoEntrada = (dto.Texto ?? "").Trim();
                if (string.IsNullOrWhiteSpace(textoEntrada))
                    return BadRequest(new { message = "El texto del comentario es obligatorio." });

                var actorIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var actorNombre = User.FindFirstValue(ClaimTypes.Name) ?? "Usuario";
                var actorRol = User.FindFirstValue(ClaimTypes.Role) ?? "Colaborador";

                if (!int.TryParse(actorIdStr, out var actorId))
                    return Unauthorized(new { message = "Token inválido: no se encontró el id del usuario." });

                var userExists = await _context.Usuarios.AnyAsync(u => u.Id == actorId);
                if (!userExists)
                    return Unauthorized(new { message = "El usuario del token no existe en la base de datos." });

                var task = await _context.Tareas.FirstOrDefaultAsync(t => t.Id == taskId && !t.IsDeleted);
                if (task == null)
                    return NotFound(new { message = "La tarea no existe o fue eliminada." });

                var roleLower = (actorRol ?? "").Trim().ToLowerInvariant();
                var isAdmin = roleLower.Contains("admin");
                var isAssigned = task.AsignadoA.HasValue && task.AsignadoA.Value == actorId;

                if (!isAdmin && !isAssigned)
                    return Forbid();

                actorNombre = CleanText(actorNombre, 120, "Usuario");
                actorRol = CleanText(actorRol, 40, "Colaborador");
                var texto = CleanText(textoEntrada, 2000, "");

                var comment = new Comentario
                {
                    IdTarea = taskId,
                    Texto = texto,
                    AutorId = actorId,
                    AutorNombre = actorNombre,
                    AutorRol = actorRol,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Comentarios.Add(comment);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Comentario enviado.",
                    comment.Id,
                    comment.IdTarea,
                    comment.Texto,
                    comment.AutorId,
                    comment.AutorNombre,
                    comment.AutorRol,
                    comment.CreatedAt
                });
            }
            catch (DbUpdateException ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;

                return BadRequest(new
                {
                    message = "No se pudo guardar el comentario por una restricción de base de datos.",
                    detail
                });
            }
            catch (Exception ex)
            {

                return BadRequest(new
                {
                    message = "No se pudo guardar el comentario (error interno).",
                    detail = ex.Message
                });
            }
        }

        private static string CleanText(string? input, int maxLen, string fallback)
        {
            var s = (input ?? "").Trim();
            if (string.IsNullOrWhiteSpace(s)) s = fallback;

            s = s.Normalize(NormalizationForm.FormC);

            s = Regex.Replace(s, @"[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]", "");

            if (maxLen > 0 && s.Length > maxLen)
                s = s.Substring(0, maxLen);

            return s;
        }
    }
}