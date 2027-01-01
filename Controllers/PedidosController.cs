using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidosController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<ActionResult<PedidoResponseDTO>> CrearPedidoCliente([FromBody] CrearPedidoClienteDTO dto)
        {
            var (idUsuario, correo) = ObtenerIdentidadJwt();
            var resultado = await _pedidoService.CrearPedidoClienteAsync(dto, idUsuario, correo);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return CreatedAtAction(nameof(ObtenerPedidoPorId), new { id = resultado.Data!.Id }, resultado.Data);
        }

        [HttpGet("mios")]
        public async Task<ActionResult<IEnumerable<PedidoResponseDTO>>> ObtenerMisPedidos()
        {
            var (idUsuario, correo) = ObtenerIdentidadJwt();
            var resultado = await _pedidoService.ObtenerMiosAsync(idUsuario, correo);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [HttpPatch("{id:int}/cancelar")]
        public async Task<ActionResult<PedidoResponseDTO>> CancelarPedidoCliente(int id)
        {
            var (idUsuario, correo) = ObtenerIdentidadJwt();
            var resultado = await _pedidoService.CancelarPorClienteAsync(id, idUsuario, correo);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpGet("admin")]
        public async Task<ActionResult<IEnumerable<PedidoResponseDTO>>> ObtenerAgendaAdmin(
            [FromQuery] string? estado,
            [FromQuery] string? canal,
            [FromQuery] DateTime? desde,
            [FromQuery] DateTime? hasta)
        {
            var resultado = await _pedidoService.ObtenerAgendaAdminAsync(estado, canal, desde, hasta);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PedidoResponseDTO>> ObtenerPedidoPorId(int id)
        {
            var (idUsuario, correo) = ObtenerIdentidadJwt();
            bool esAdmin = User.IsInRole(Roles.Admin);

            var resultado = await _pedidoService.ObtenerPorIdAsync(id, idUsuario, correo, esAdmin);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost("admin")]
        public async Task<ActionResult<PedidoResponseDTO>> CrearPedidoAdmin([FromBody] CrearPedidoAdminDTO dto)
        {
            var resultado = await _pedidoService.CrearPedidoAdminAsync(dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return CreatedAtAction(nameof(ObtenerPedidoPorId), new { id = resultado.Data!.Id }, resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPatch("{id:int}/estado")]
        public async Task<ActionResult<PedidoResponseDTO>> CambiarEstadoPedido(
            int id,
            [FromBody] CambiarEstadoPedidoDTO dto)
        {
            var resultado = await _pedidoService.CambiarEstadoAsync(id, dto.Estado);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPatch("{id:int}/anticipo")]
        public async Task<ActionResult<PedidoResponseDTO>> RegistrarAnticipoPedido(
            int id,
            [FromBody] RegistrarAnticipoPedidoDTO dto)
        {
            var resultado = await _pedidoService.RegistrarAnticipoAsync(id, dto.Anticipo);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        private (int? IdUsuario, string? Correo) ObtenerIdentidadJwt()
        {
            int? idUsuario = null;
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idClaim, out int idParseado))
            {
                idUsuario = idParseado;
            }

            var correo = User.FindFirst(ClaimTypes.Email)?.Value
                         ?? User.FindFirst(ClaimTypes.Name)?.Value;

            return (idUsuario, correo);
        }
    }
}

