using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostresController : ControllerBase
    {
        private readonly IPostreService _postreService;

        public PostresController(IPostreService postreService)
        {
            _postreService = postreService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<PostreResponseDTO>>> GetPostres()
        {
            var postres = await _postreService.ObtenerTodosAsync();
            return Ok(postres);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpGet("admin")]
        public async Task<ActionResult<IEnumerable<PostreResponseDTO>>> GetPostresAdmin()
        {
            var postres = await _postreService.ObtenerTodosAdminAsync();
            return Ok(postres);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<PostreResponseDTO>> GetPostrePorId(int id)
        {
            bool esAdmin = User.IsInRole(Roles.Admin);
            var postre = await _postreService.ObtenerPorIdAsync(id, incluirInactivos: esAdmin);
            if (postre == null)
            {
                return NotFound(new { mensaje = $"No se encontró el postre con ID {id}." });
            }

            return Ok(postre);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<ActionResult<PostreResponseDTO>> PostPostre([FromBody] PostreRequestDTO nuevoPostre)
        {
            var resultado = await _postreService.CrearAsync(nuevoPostre);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return CreatedAtAction(nameof(GetPostrePorId), new { id = resultado.Data!.Id }, resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<PostreResponseDTO>> PutPostre(int id, [FromBody] PostreRequestDTO postreActualizado)
        {
            var resultado = await _postreService.ActualizarAsync(id, postreActualizado);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPatch("{id:int}/estado")]
        public async Task<ActionResult<PostreResponseDTO>> PatchEstadoPostre(int id, [FromBody] CambiarEstadoPostreDTO dto)
        {
            var resultado = await _postreService.CambiarEstadoAsync(id, dto.Activo);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeletePostre(int id)
        {
            var resultado = await _postreService.EliminarAsync(id);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return NoContent();
        }
    }
}
