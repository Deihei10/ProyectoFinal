using Effica.Api.Data;
using Effica.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Effica.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class GroupsController : ControllerBase
    {
        private readonly EfficaContext _db;
        public GroupsController(EfficaContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var groups = await _db.GruposTrabajo
                .AsNoTracking()
                .OrderBy(g => g.Nombre)
                .Select(g => new
                {
                    id = g.Id,
                    nombre = g.Nombre,
                    descripcion = g.Descripcion,
                    isActive = g.IsActive,
                    createdAt = g.CreatedAt
                })
                .ToListAsync();

            return Ok(groups);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGroupDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest(new { message = "Nombre es obligatorio." });

            var nombre = dto.Nombre.Trim();

            var exists = await _db.GruposTrabajo.AnyAsync(g => g.Nombre == nombre);
            if (exists) return BadRequest(new { message = "Ya existe un área con ese nombre." });

            var group = new GrupoTrabajo
            {
                Nombre = nombre,
                Descripcion = dto.Descripcion?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _db.GruposTrabajo.Add(group);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Área creada.", id = group.Id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGroupDto dto)
        {
            var group = await _db.GruposTrabajo.FirstOrDefaultAsync(g => g.Id == id);
            if (group == null) return NotFound(new { message = "Área no existe." });

            if (!string.IsNullOrWhiteSpace(dto.Nombre))
            {
                var newName = dto.Nombre.Trim();
                var exists = await _db.GruposTrabajo.AnyAsync(g => g.Id != id && g.Nombre == newName);
                if (exists) return BadRequest(new { message = "Ya existe un área con ese nombre." });
                group.Nombre = newName;
            }

            if (dto.Descripcion != null)
                group.Descripcion = dto.Descripcion.Trim();

            await _db.SaveChangesAsync();
            return Ok(new { message = "Área actualizada." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> HardDelete(int id)
        {
            var group = await _db.GruposTrabajo.FirstOrDefaultAsync(g => g.Id == id);
            if (group == null) return NotFound(new { message = "Área no existe." });

            var links = await _db.UsuarioGruposTrabajo.Where(x => x.GrupoTrabajoId == id).ToListAsync();
            if (links.Count > 0)
                _db.UsuarioGruposTrabajo.RemoveRange(links);

            var tasks = await _db.Tareas.Where(t => t.GrupoTrabajoId == id).ToListAsync();
            if (tasks.Count > 0)
                _db.Tareas.RemoveRange(tasks);

            _db.GruposTrabajo.Remove(group);

            await _db.SaveChangesAsync();
            return Ok(new { message = "Área eliminada completamente de la base de datos." });
        }
    }

    public class CreateGroupDto
    {
        public string Nombre { get; set; } = "";
        public string? Descripcion { get; set; }
    }

    public class UpdateGroupDto
    {
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
    }
}