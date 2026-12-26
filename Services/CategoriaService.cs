using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Pasteleria.Data;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly PasteleriaContext _context;

        public CategoriaService(PasteleriaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoriaResponseDTO>> ObtenerTodasAsync()
        {
            return await _context.Categorias
                .AsNoTracking()
                .OrderBy(c => c.NombreCategoria)
                .Select(c => new CategoriaResponseDTO
                {
                    Id = c.IdCategoria,
                    Nombre = c.NombreCategoria
                })
                .ToListAsync();
        }

        public async Task<CategoriaResponseDTO?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias
                .AsNoTracking()
                .Where(c => c.IdCategoria == id)
                .Select(c => new CategoriaResponseDTO
                {
                    Id = c.IdCategoria,
                    Nombre = c.NombreCategoria
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ServiceResult<CategoriaResponseDTO>> CrearAsync(CategoriaRequestDTO dto)
        {
            var nombreNormalizado = dto.Nombre.Trim();
            if (string.IsNullOrWhiteSpace(nombreNormalizado))
            {
                return ServiceResult<CategoriaResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El nombre de la categoría no puede estar vacío.");
            }

            bool existeDuplicado = await _context.Categorias
                .AnyAsync(c => c.NombreCategoria.ToLower() == nombreNormalizado.ToLower());

            if (existeDuplicado)
            {
                return ServiceResult<CategoriaResponseDTO>.Fail(
                    StatusCodes.Status409Conflict,
                    "Ya existe una categoría con ese nombre.");
            }

            var nuevaCategoria = new Categorias
            {
                NombreCategoria = nombreNormalizado
            };

            _context.Categorias.Add(nuevaCategoria);
            await _context.SaveChangesAsync();

            var response = new CategoriaResponseDTO
            {
                Id = nuevaCategoria.IdCategoria,
                Nombre = nuevaCategoria.NombreCategoria
            };

            return ServiceResult<CategoriaResponseDTO>.Created(response);
        }

        public async Task<ServiceResult<CategoriaResponseDTO>> ActualizarAsync(int id, CategoriaRequestDTO dto)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return ServiceResult<CategoriaResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró la categoría con ID {id}.");
            }

            var nombreNormalizado = dto.Nombre.Trim();
            if (string.IsNullOrWhiteSpace(nombreNormalizado))
            {
                return ServiceResult<CategoriaResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El nombre de la categoría no puede estar vacío.");
            }

            bool existeDuplicado = await _context.Categorias
                .AnyAsync(c => c.IdCategoria != id && c.NombreCategoria.ToLower() == nombreNormalizado.ToLower());

            if (existeDuplicado)
            {
                return ServiceResult<CategoriaResponseDTO>.Fail(
                    StatusCodes.Status409Conflict,
                    "Ya existe otra categoría con ese nombre.");
            }

            categoria.NombreCategoria = nombreNormalizado;
            await _context.SaveChangesAsync();

            var response = new CategoriaResponseDTO
            {
                Id = categoria.IdCategoria,
                Nombre = categoria.NombreCategoria
            };

            return ServiceResult<CategoriaResponseDTO>.Ok(response);
        }

        public async Task<ServiceResult> EliminarAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return ServiceResult.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró la categoría con ID {id}.");
            }

            bool tienePostresAsociados = await _context.Postres.AnyAsync(p => p.IdCategoria == id);
            if (tienePostresAsociados)
            {
                return ServiceResult.Fail(
                    StatusCodes.Status409Conflict,
                    "No se puede eliminar la categoría porque tiene postres asociados.");
            }

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok(StatusCodes.Status204NoContent);
        }
    }
}

