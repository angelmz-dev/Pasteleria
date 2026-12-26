using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Pasteleria.Data;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Services
{
    public class PostreService : IPostreService
    {
        private readonly PasteleriaContext _context;

        public PostreService(PasteleriaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PostreResponseDTO>> ObtenerTodosAsync()
        {
            return await _context.Postres
                .AsNoTracking()
                .OrderBy(p => p.Postre)
                .Select(p => new PostreResponseDTO
                {
                    Id = p.IdPostre,
                    Nombre = p.Postre,
                    Precio = p.PrecioActual,
                    IdCategoria = p.IdCategoria,
                    CategoriaNombre = p.Categorias != null ? p.Categorias.NombreCategoria : "General"
                })
                .ToListAsync();
        }

        public async Task<PostreResponseDTO?> ObtenerPorIdAsync(int id)
        {
            return await _context.Postres
                .AsNoTracking()
                .Where(p => p.IdPostre == id)
                .Select(p => new PostreResponseDTO
                {
                    Id = p.IdPostre,
                    Nombre = p.Postre,
                    Precio = p.PrecioActual,
                    IdCategoria = p.IdCategoria,
                    CategoriaNombre = p.Categorias != null ? p.Categorias.NombreCategoria : "General"
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ServiceResult<PostreResponseDTO>> CrearAsync(PostreRequestDTO dto)
        {
            var nombreNormalizado = dto.Nombre.Trim();
            if (string.IsNullOrWhiteSpace(nombreNormalizado))
            {
                return ServiceResult<PostreResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El nombre del postre no puede estar vacío.");
            }

            var categoria = await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCategoria == dto.IdCategoria);

            if (categoria == null)
            {
                return ServiceResult<PostreResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "La categoría ingresada no existe.");
            }

            var nuevoPostre = new Postres
            {
                Postre = nombreNormalizado,
                PrecioActual = dto.Precio,
                IdCategoria = dto.IdCategoria
            };

            _context.Postres.Add(nuevoPostre);
            await _context.SaveChangesAsync();

            var response = new PostreResponseDTO
            {
                Id = nuevoPostre.IdPostre,
                Nombre = nuevoPostre.Postre,
                Precio = nuevoPostre.PrecioActual,
                IdCategoria = nuevoPostre.IdCategoria,
                CategoriaNombre = categoria.NombreCategoria
            };

            return ServiceResult<PostreResponseDTO>.Created(response);
        }

        public async Task<ServiceResult<PostreResponseDTO>> ActualizarAsync(int id, PostreRequestDTO dto)
        {
            var postre = await _context.Postres.FindAsync(id);
            if (postre == null)
            {
                return ServiceResult<PostreResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el postre con ID {id}.");
            }

            var nombreNormalizado = dto.Nombre.Trim();
            if (string.IsNullOrWhiteSpace(nombreNormalizado))
            {
                return ServiceResult<PostreResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El nombre del postre no puede estar vacío.");
            }

            var categoria = await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCategoria == dto.IdCategoria);

            if (categoria == null)
            {
                return ServiceResult<PostreResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "La categoría ingresada no existe.");
            }

            postre.Postre = nombreNormalizado;
            postre.PrecioActual = dto.Precio;
            postre.IdCategoria = dto.IdCategoria;

            await _context.SaveChangesAsync();

            var response = new PostreResponseDTO
            {
                Id = postre.IdPostre,
                Nombre = postre.Postre,
                Precio = postre.PrecioActual,
                IdCategoria = postre.IdCategoria,
                CategoriaNombre = categoria.NombreCategoria
            };

            return ServiceResult<PostreResponseDTO>.Ok(response);
        }

        public async Task<ServiceResult> EliminarAsync(int id)
        {
            var postre = await _context.Postres.FindAsync(id);
            if (postre == null)
            {
                return ServiceResult.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el postre con ID {id}.");
            }

            bool tieneVentas = await _context.DetallesVentas.AnyAsync(d => d.IdPostre == id);
            if (tieneVentas)
            {
                return ServiceResult.Fail(
                    StatusCodes.Status409Conflict,
                    "No se puede eliminar el postre porque tiene ventas históricas asociadas.");
            }

            _context.Postres.Remove(postre);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok(StatusCodes.Status204NoContent);
        }
    }
}
