using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pasteleria.Data;
using Pasteleria.DTOs;
using Pasteleria.Models;

namespace Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VentasController : ControllerBase
    {
        private readonly PasteleriaContext _context;

        public VentasController(PasteleriaContext context)
        {
            _context = context;
        }

        [HttpPost("pagar")]
        public async Task<IActionResult> ProcesarPago([FromBody] List<ItemCarritoDTO> carritoCliente)
        {
            if (carritoCliente == null || carritoCliente.Count == 0)
            {
                return BadRequest(new { mensaje = "El carrito está vacío." });
            }

            foreach (var item in carritoCliente)
            {
                if (item.Cantidad <= 0)
                {
                    return BadRequest(new { mensaje = $"La cantidad para el postre con ID {item.IdPostre} debe ser mayor a 0." });
                }
            }

            Usuarios? usuario = null;
            var idUsuarioClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idUsuarioClaim, out int idUsuario))
            {
                usuario = await _context.Usuarios.FindAsync(idUsuario);
            }

            if (usuario == null)
            {
                var correoUsuario = User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst(ClaimTypes.Name)?.Value;
                if (!string.IsNullOrWhiteSpace(correoUsuario))
                {
                    var correoNormalizado = correoUsuario.Trim().ToLowerInvariant();
                    usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo.ToLower() == correoNormalizado);
                }
            }

            if (usuario == null)
            {
                return Unauthorized(new { mensaje = "Usuario no encontrado." });
            }

            var idsPostres = carritoCliente.Select(i => i.IdPostre).Distinct().ToList();
            var postresDb = await _context.Postres
                .AsNoTracking()
                .Where(p => idsPostres.Contains(p.IdPostre))
                .ToDictionaryAsync(p => p.IdPostre);

            decimal totalReal = 0;
            var detallesNuevos = new List<Detalles>();

            foreach (var item in carritoCliente)
            {
                if (!postresDb.TryGetValue(item.IdPostre, out var postreDb))
                {
                    return NotFound(new { mensaje = $"El postre con ID {item.IdPostre} ya no existe." });
                }

                if (!postreDb.Activo)
                {
                    return BadRequest(new { mensaje = $"El postre '{postreDb.Postre}' no está disponible actualmente." });
                }

                totalReal += postreDb.PrecioActual * item.Cantidad;

                detallesNuevos.Add(new Detalles
                {
                    IdPostre = postreDb.IdPostre,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = postreDb.PrecioActual
                });
            }

            // Persistimos cabecera y detalles en una única operación atómica mediante la propiedad de navegación
            var nuevaVenta = new Ventas
            {
                IdUsuario = usuario.IdUsuario,
                FechaVenta = DateTime.Now,
                Total = totalReal,
                Detalles = detallesNuevos
            };

            _context.Ventas.Add(nuevaVenta);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Pago procesado con éxito",
                totalCobrado = totalReal,
                idTicket = nuevaVenta.IdVenta
            });
        }
    }
}