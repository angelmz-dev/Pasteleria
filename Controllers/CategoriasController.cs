using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<CategoriaResponseDTO>>> GetCategorias()
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            return Ok(categorias);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<CategoriaResponseDTO>> GetCategoriaPorId(int id)
        {
            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria == null)
            {
                return NotFound(new { mensaje = $"No se encontró la categoría con ID {id}." });
            }

            return Ok(categoria);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<ActionResult<CategoriaResponseDTO>> PostCategoria([FromBody] CategoriaRequestDTO nuevaCategoria)
        {
            var resultado = await _categoriaService.CrearAsync(nuevaCategoria);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return CreatedAtAction(nameof(GetCategoriaPorId), new { id = resultado.Data!.Id }, resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<CategoriaResponseDTO>> PutCategoria(int id, [FromBody] CategoriaRequestDTO categoriaActualizada)
        {
            var resultado = await _categoriaService.ActualizarAsync(id, categoriaActualizada);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return Ok(resultado.Data);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var resultado = await _categoriaService.EliminarAsync(id);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Error });
            }

            return NoContent();
        }
    }
}