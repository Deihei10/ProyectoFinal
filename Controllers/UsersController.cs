using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Effica.Api.Data;
using Effica.Api.DTOs;
using Effica.Api.Models;
using Effica.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Effica.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly EfficaContext _context;
        private readonly JwtService _jwtService;
        private readonly PasswordService _passwordService;

        public UsersController(EfficaContext context, JwtService jwtService, PasswordService passwordService)
        {
            _context = context;
            _jwtService = jwtService;
            _passwordService = passwordService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] UserRegisterDto dto)
        {
            var nombre = (dto?.Nombre ?? dto?.Name ?? "").Trim();
            var correoInput = (dto?.Correo ?? dto?.Email ?? "").Trim();
            var password = (dto?.Contrasena ?? dto?.Password ?? "");

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(correoInput) ||
                string.IsNullOrWhiteSpace(password))
                return BadRequest(new { message = "Datos incompletos." });

            var correo = correoInput.ToLowerInvariant();

            if (await _context.Usuarios.AnyAsync(u => u.Correo == correo))
                return BadRequest(new { message = "El correo ya existe." });

            var usuario = new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                Rol = "Administrador",
                Cargo = "Administrador",
                Contrasena = _passwordService.HashPassword(password),
                IsActive = true,
                MustChangePassword = false,
                CreatedAt = DateTime.UtcNow,
                PasswordChangedAt = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Administrador registrado correctamente." });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var correoInput = (dto?.Correo ?? dto?.Email ?? "").Trim();
            var password = (dto?.Contrasena ?? dto?.Password ?? "");

            var correo = correoInput.ToLowerInvariant();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);

            if (usuario == null || !_passwordService.VerifyPassword(password, usuario.Contrasena))
                return Unauthorized(new { message = "Credenciales inválidas." });

            if (!usuario.IsActive)
                return Unauthorized(new { message = "Usuario inactivo." });

            var token = _jwtService.GenerateToken(usuario);

            return Ok(new
            {
                token,
                user = new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Correo,
                    usuario.Rol,
                    usuario.Cargo
                }
            });
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    Correo = u.Correo,
                    Rol = u.Rol,
                    u.IsActive,
                    u.MustChangePassword
                })
                .ToListAsync();

            var map = await _context.UsuarioGruposTrabajo
                .AsNoTracking()
                .Join(_context.GruposTrabajo.AsNoTracking(),
                      ug => ug.GrupoTrabajoId,
                      g => g.Id,
                      (ug, g) => new { ug.UsuarioId, GrupoTrabajoId = g.Id, GrupoTrabajoNombre = g.Nombre })
                .ToListAsync();

            var byUser = map
                .GroupBy(x => x.UsuarioId)
                .ToDictionary(g => g.Key, g => g.First());

            var result = users.Select(u =>
            {
                byUser.TryGetValue(u.Id, out var gg);
                return new
                {
                    id = u.Id,
                    nombre = u.Nombre,
                    correo = u.Correo,
                    rol = u.Rol,
                    isActive = u.IsActive,
                    mustChangePassword = u.MustChangePassword,
                    grupoTrabajoId = gg?.GrupoTrabajoId,
                    grupoTrabajoNombre = gg?.GrupoTrabajoNombre
                };
            });

            return Ok(result);
        }

        [HttpGet("assignees")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetAssignees([FromQuery] int? groupId = null)
        {
            var q = _context.Usuarios.AsNoTracking()
                .Where(u => u.IsActive && u.Rol == "Colaborador");

            if (groupId.HasValue && groupId.Value > 0)
            {
                var uidInGroup = _context.UsuarioGruposTrabajo
                    .AsNoTracking()
                    .Where(ug => ug.GrupoTrabajoId == groupId.Value)
                    .Select(ug => ug.UsuarioId);

                q = q.Where(u => uidInGroup.Contains(u.Id));
            }

            var list = await q
                .OrderBy(u => u.Nombre)
                .Select(u => new { id = u.Id, nombre = u.Nombre, correo = u.Correo })
                .ToListAsync();

            return Ok(list);
        }

        public class AdminCreateUserDto
        {
            public string? Nombre { get; set; }
            public string? Name { get; set; }
            public string? Correo { get; set; }
            public string? Email { get; set; }
            public string? Rol { get; set; }
            public string? Role { get; set; }
            public int? GrupoTrabajoId { get; set; }
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Invite([FromBody] AdminCreateUserDto dto)
        {
            var nombre = (dto?.Nombre ?? dto?.Name ?? "").Trim();
            var correoInput = (dto?.Correo ?? dto?.Email ?? "").Trim();
            var rol = (dto?.Rol ?? dto?.Role ?? "Colaborador").Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(correoInput))
                return BadRequest(new { message = "Nombre y correo son obligatorios." });

            if (rol != "Administrador" && rol != "Colaborador")
                return BadRequest(new { message = "Rol inválido." });

            var gid = dto?.GrupoTrabajoId;

            if (rol == "Colaborador" && (!gid.HasValue || gid.Value <= 0))
                return BadRequest(new { message = "Debes asignar un área al Colaborador." });

            var correo = correoInput.ToLowerInvariant();

            if (await _context.Usuarios.AnyAsync(u => u.Correo == correo))
                return BadRequest(new { message = "El correo ya existe." });

            var tempPassword = GenerateTempPassword(10);

            var usuario = new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                Rol = rol,
                Cargo = rol,
                Contrasena = _passwordService.HashPassword(tempPassword),
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTime.UtcNow,
                PasswordChangedAt = DateTime.UtcNow
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            if (gid.HasValue && gid.Value > 0)
            {
                var existsGroup = await _context.GruposTrabajo.AnyAsync(g => g.Id == gid.Value);
                if (!existsGroup)
                    return BadRequest(new { message = "El área no existe." });

                _context.UsuarioGruposTrabajo.Add(new UsuarioGrupoTrabajo
                {
                    UsuarioId = usuario.Id,
                    GrupoTrabajoId = gid.Value
                });

                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                message = "Usuario invitado correctamente.",
                temporaryPassword = tempPassword,
                userId = usuario.Id
            });
        }


        public class UpdateUserDto
        {
            public string? Nombre { get; set; }
            public string? Correo { get; set; }
            public string? Rol { get; set; }
            public bool? IsActive { get; set; }
            public bool? ForceMustChangePassword { get; set; }
            public int? GrupoTrabajoId { get; set; }
            public bool? GrupoTrabajoIdTouched { get; set; }
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
            if (u == null) return NotFound(new { message = "Usuario no encontrado." });

            var nombre = (dto?.Nombre ?? "").Trim();
            var correoInput = (dto?.Correo ?? "").Trim();
            var rol = (dto?.Rol ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(nombre)) u.Nombre = nombre;

            if (!string.IsNullOrWhiteSpace(correoInput))
            {
                var correo = correoInput.ToLowerInvariant();
                var exists = await _context.Usuarios.AnyAsync(x => x.Correo == correo && x.Id != id);
                if (exists) return BadRequest(new { message = "El correo ya existe." });
                u.Correo = correo;
            }

            if (!string.IsNullOrWhiteSpace(rol))
            {
                if (rol != "Administrador" && rol != "Colaborador")
                    return BadRequest(new { message = "Rol inválido." });

                u.Rol = rol;
                u.Cargo = rol;
            }

            if (dto?.IsActive.HasValue == true) u.IsActive = dto.IsActive.Value;

            if (dto?.ForceMustChangePassword.HasValue == true && dto.ForceMustChangePassword.Value)
                u.MustChangePassword = true;

            if (dto?.GrupoTrabajoIdTouched.HasValue == true && dto.GrupoTrabajoIdTouched.Value)
            {
                var gid = dto.GrupoTrabajoId;

                if (u.Rol == "Colaborador" && (!gid.HasValue || gid.Value <= 0))
                    return BadRequest(new { message = "Un Colaborador debe tener un área." });

                var links = await _context.UsuarioGruposTrabajo.Where(x => x.UsuarioId == id).ToListAsync();
                if (links.Count > 0) _context.UsuarioGruposTrabajo.RemoveRange(links);

                if (gid.HasValue && gid.Value > 0)
                {
                    var existsGroup = await _context.GruposTrabajo.AnyAsync(g => g.Id == gid.Value);
                    if (!existsGroup) return BadRequest(new { message = "El área no existe." });

                    _context.UsuarioGruposTrabajo.Add(new UsuarioGrupoTrabajo
                    {
                        UsuarioId = id,
                        GrupoTrabajoId = gid.Value
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Usuario actualizado." });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Id == id);
            if (u == null) return NotFound(new { message = "Usuario no encontrado." });

            _context.Usuarios.Remove(u);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuario eliminado definitivamente." });
        }

        public class ChangePasswordDto
        {
            public string? CurrentPassword { get; set; }
            public string? Actual { get; set; }
            public string? NewPassword { get; set; }
            public string? Nueva { get; set; }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var current = (dto?.CurrentPassword ?? dto?.Actual ?? "").Trim();
            var next = (dto?.NewPassword ?? dto?.Nueva ?? "").Trim();

            if (string.IsNullOrWhiteSpace(current) || string.IsNullOrWhiteSpace(next))
                return BadRequest(new { message = "Datos incompletos." });

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                return Unauthorized(new { message = "Token inválido." });

            var u = await _context.Usuarios.FirstOrDefaultAsync(x => x.Id == userId);
            if (u == null) return Unauthorized(new { message = "Usuario no encontrado." });

            if (!_passwordService.VerifyPassword(current, u.Contrasena))
                return BadRequest(new { message = "Contraseña actual incorrecta." });

            u.Contrasena = _passwordService.HashPassword(next);
            u.MustChangePassword = false;
            u.PasswordChangedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Contraseña actualizada correctamente." });
        }

        private static string GenerateTempPassword(int length)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789@#";
            var bytes = new byte[length];
            RandomNumberGenerator.Fill(bytes);

            var result = new char[length];
            for (int i = 0; i < length; i++)
                result[i] = chars[bytes[i] % chars.Length];

            return new string(result);
        }
    }
}