using Effica.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Effica.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class ActivityController : ControllerBase
{
    private readonly EfficaContext _db;
    public ActivityController(EfficaContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int days = 14)
    {
        if (days < 1) days = 1;
        if (days > 365) days = 365;

        var from = DateTime.UtcNow.AddDays(-days);

        var logs = await _db.ActivityLogs
            .Where(a => a.CreatedAt >= from)
            .OrderByDescending(a => a.CreatedAt)
            .Take(250)
            .Select(a => new
            {
                id = a.Id,
                tipo = a.Tipo,
                detalle = a.Detalle,
                createdAt = a.CreatedAt,
                actorCorreo = a.ActorCorreo,
                actorRol = a.ActorRol,
                targetCorreo = a.TargetCorreo,
                grupoNombre = a.GrupoNombre,
                taskTitulo = a.TaskTitulo,
                oldEstado = a.OldEstado,
                newEstado = a.NewEstado,
                resultado = a.Resultado
            })
            .ToListAsync();

        return Ok(logs);
    }
}