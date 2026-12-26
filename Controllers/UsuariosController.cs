using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pasteleria.Data;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly PasteleriaContext _context;
        private readonly ITokenService _tokenService;

        public UsuariosController(PasteleriaContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("registrar")]
        public async Task<ActionResult> Registrar([FromBody] UsuarioDTO peticion)
        {
            var correoNormalizado = peticion.Correo.Trim().ToLowerInvariant();

            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.Correo.ToLower() == correoNormalizado);

            if (usuarioExiste)
            {
                return BadRequest(new { mensaje = "El correo ya está en uso." });
            }

            string hashGenerado = BCrypt.Net.BCrypt.HashPassword(peticion.Contrasena);

            var nuevoUsuario = new Usuarios
            {
                Correo = correoNormalizado,
                ContrasenaHash = hashGenerado,
                // Ignoramos cualquier rol externo y asignamos siempre Cliente
                Rol = Roles.Cliente
            };

            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "¡Usuario registrado con éxito!" });
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Iniciar([FromBody] UsuarioDTO peticion)
        {
            var correoNormalizado = peticion.Correo.Trim().ToLowerInvariant();

            var usuarioEnBD = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo.ToLower() == correoNormalizado);

            if (usuarioEnBD == null)
            {
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
            }

            bool contrasenaCorrecta = BCrypt.Net.BCrypt.Verify(peticion.Contrasena, usuarioEnBD.ContrasenaHash);
            if (!contrasenaCorrecta)
            {
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
            }

            var rolNormalizado = Roles.Normalizar(usuarioEnBD.Rol);
            string tokenJWT = _tokenService.GenerarToken(usuarioEnBD);

            return Ok(new LoginResponseDTO
            {
                Token = tokenJWT,
                Correo = usuarioEnBD.Correo,
                Rol = rolNormalizado,
                Mensaje = "¡Login exitoso!"
            });
        }
    }
}
