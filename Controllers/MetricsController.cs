using Effica.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Effica.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class MetricsController : ControllerBase
    {
        private readonly EfficaContext _db;
        public MetricsController(EfficaContext db) => _db = db;

        [HttpGet("status")]
        public async Task<IActionResult> Status([FromQuery] int? groupId = null)
        {
            var q = _db.Tareas.Where(t => !t.IsDeleted);

            if (groupId.HasValue && groupId.Value > 0)
                q = q.Where(t => t.GrupoTrabajoId == groupId.Value);

            var hoy = DateTime.UtcNow.Date;

            var abiertas = await q.Where(t => t.Estado != "Cerrado").ToListAsync();

            var atrasado = abiertas.Count(t =>
                t.FechaLimite.HasValue &&
                t.FechaLimite.GetValueOrDefault().Date < hoy &&
                t.Estado != "Finalizado"
            );

            var enProceso = abiertas.Count(t => t.Estado == "En proceso");
            var novedad = abiertas.Count(t => t.Estado == "Novedad");
            var pendiente = abiertas.Count(t => t.Estado == "Pendiente" || t.Estado == "Asignado");
            var finalizadoPendienteAprob = abiertas.Count(t => t.Estado == "Finalizado");

            return Ok(new[]
            {
                new { estado = "Pendiente", cantidad = pendiente },
                new { estado = "En proceso", cantidad = enProceso },
                new { estado = "Novedad", cantidad = novedad },
                new { estado = "Atrasado", cantidad = atrasado },
                new { estado = "Finalizado (por aprobar)", cantidad = finalizadoPendienteAprob }
            });
        }

        [HttpGet("monthly")]
        public async Task<IActionResult> Monthly([FromQuery] int year, [FromQuery] int? groupId = null)
        {
            if (year <= 0) return BadRequest(new { message = "year inválido." });

            var baseQ = _db.Tareas.Where(t => !t.IsDeleted);
            if (groupId.HasValue && groupId.Value > 0)
                baseQ = baseQ.Where(t => t.GrupoTrabajoId == groupId.Value);

            var hoy = DateTime.UtcNow.Date;

            var result = new List<object>();

            for (int m = 1; m <= 12; m++)
            {
                var start = new DateTime(year, m, 1);
                var end = start.AddMonths(1);

                var abiertasHastaMes = await baseQ
                    .Where(t => t.CreatedAt < end && t.Estado != "Cerrado")
                    .ToListAsync();

                var atrasado = abiertasHastaMes.Count(t =>
                    t.FechaLimite.HasValue &&
                    t.FechaLimite.GetValueOrDefault().Date < hoy &&
                    t.Estado != "Finalizado"
                );

                var enProceso = abiertasHastaMes.Count(t => t.Estado == "En proceso");

                var cerradasMes = await baseQ
                    .Where(t => t.Estado == "Cerrado"
                        && t.FechaFinalizacion.HasValue
                        && t.FechaFinalizacion.GetValueOrDefault() >= start
                        && t.FechaFinalizacion.GetValueOrDefault() < end)
                    .ToListAsync();

                var cerradoATiempo = cerradasMes.Count(t =>
                    !t.FechaLimite.HasValue ||
                    t.FechaFinalizacion.GetValueOrDefault().Date <= t.FechaLimite.GetValueOrDefault().Date
                );

                var cerradoAtrasado = cerradasMes.Count(t =>
                    t.FechaLimite.HasValue &&
                    t.FechaFinalizacion.GetValueOrDefault().Date > t.FechaLimite.GetValueOrDefault().Date
                );

                result.Add(new
                {
                    month = m,
                    enProceso,
                    atrasado,
                    cerradoATiempo,
                    cerradoAtrasado
                });
            }

            return Ok(result);
        }


        [HttpGet("completion")]
        public async Task<IActionResult> Completion(
            [FromQuery] int? year = null,
            [FromQuery] int? month = null,
            [FromQuery] int? userId = null)
        {
            var y = (year.HasValue && year.Value > 0) ? year.Value : DateTime.UtcNow.Year;

            DateTime start;
            DateTime end;

            if (month.HasValue && month.Value > 0)
            {
                if (month.Value < 1 || month.Value > 12)
                    return BadRequest(new { message = "month inválido." });

                start = new DateTime(y, month.Value, 1);
                end = start.AddMonths(1);
            }
            else
            {
                start = new DateTime(y, 1, 1);
                end = start.AddYears(1);
            }

            var q = _db.Tareas.AsNoTracking()
                .Where(t => !t.IsDeleted)
                .Where(t => t.Estado == "Cerrado")
                .Where(t => t.FechaFinalizacion.HasValue)
                .Where(t => t.FechaFinalizacion!.Value >= start && t.FechaFinalizacion!.Value < end);

            if (userId.HasValue && userId.Value > 0)
                q = q.Where(t => t.AsignadoA == userId.Value);

            var total = await q.CountAsync();

            var onTime = await q.CountAsync(t =>
                !t.FechaLimite.HasValue ||
                t.FechaFinalizacion!.Value.Date <= t.FechaLimite!.Value.Date
            );

            var late = await q.CountAsync(t =>
                t.FechaLimite.HasValue &&
                t.FechaFinalizacion!.Value.Date > t.FechaLimite!.Value.Date
            );

            return Ok(new
            {
                year = y,
                month,
                userId,
                onTime,
                late,
                total
            });
        }
    }
}