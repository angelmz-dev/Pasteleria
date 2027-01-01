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
                .Where(p => p.Activo)
                .OrderBy(p => p.Postre)
                .Select(p => new PostreResponseDTO
                {
                    Id = p.IdPostre,
                    Nombre = p.Postre,
                    Descripcion = p.Descripcion,
                    Precio = p.PrecioActual,
                    ImagenUrl = p.ImagenUrl,
                    EsPersonalizable = p.EsPersonalizable,
                    Activo = p.Activo,
                    IdCategoria = p.IdCategoria,
                    CategoriaNombre = p.Categorias != null ? p.Categorias.NombreCategoria : "General"
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PostreResponseDTO>> ObtenerTodosAdminAsync()
        {
            return await _context.Postres
                .AsNoTracking()
                .OrderByDescending(p => p.Activo)
                .ThenBy(p => p.Postre)
                .Select(p => new PostreResponseDTO
                {
                    Id = p.IdPostre,
                    Nombre = p.Postre,
                    Descripcion = p.Descripcion,
                    Precio = p.PrecioActual,
                    ImagenUrl = p.ImagenUrl,
                    EsPersonalizable = p.EsPersonalizable,
                    Activo = p.Activo,
                    IdCategoria = p.IdCategoria,
                    CategoriaNombre = p.Categorias != null ? p.Categorias.NombreCategoria : "General"
                })
                .ToListAsync();
        }

        public async Task<PostreResponseDTO?> ObtenerPorIdAsync(int id, bool incluirInactivos = false)
        {
            var query = _context.Postres
                .AsNoTracking()
                .Where(p => p.IdPostre == id);

            if (!incluirInactivos)
            {
                query = query.Where(p => p.Activo);
            }

            return await query
                .Select(p => new PostreResponseDTO
                {
                    Id = p.IdPostre,
                    Nombre = p.Postre,
                    Descripcion = p.Descripcion,
                    Precio = p.PrecioActual,
                    ImagenUrl = p.ImagenUrl,
                    EsPersonalizable = p.EsPersonalizable,
                    Activo = p.Activo,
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
                Descripcion = NormalizarTextoOpcional(dto.Descripcion),
                PrecioActual = dto.Precio,
                ImagenUrl = NormalizarTextoOpcional(dto.ImagenUrl),
                EsPersonalizable = dto.EsPersonalizable,
                Activo = dto.Activo,
                IdCategoria = dto.IdCategoria
            };

            _context.Postres.Add(nuevoPostre);
            await _context.SaveChangesAsync();

            var response = MapearAResponse(nuevoPostre, categoria.NombreCategoria);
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
            postre.Descripcion = NormalizarTextoOpcional(dto.Descripcion);
            postre.PrecioActual = dto.Precio;
            postre.ImagenUrl = NormalizarTextoOpcional(dto.ImagenUrl);
            postre.EsPersonalizable = dto.EsPersonalizable;
            postre.Activo = dto.Activo;
            postre.IdCategoria = dto.IdCategoria;

            await _context.SaveChangesAsync();

            var response = MapearAResponse(postre, categoria.NombreCategoria);
            return ServiceResult<PostreResponseDTO>.Ok(response);
        }

        public async Task<ServiceResult<PostreResponseDTO>> CambiarEstadoAsync(int id, bool activo)
        {
            var postre = await _context.Postres
                .Include(p => p.Categorias)
                .FirstOrDefaultAsync(p => p.IdPostre == id);

            if (postre == null)
            {
                return ServiceResult<PostreResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el postre con ID {id}.");
            }

            postre.Activo = activo;
            await _context.SaveChangesAsync();

            var categoriaNombre = postre.Categorias?.NombreCategoria ?? "General";
            return ServiceResult<PostreResponseDTO>.Ok(MapearAResponse(postre, categoriaNombre));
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

            bool tienePedidos = await _context.DetallesPedidos.AnyAsync(d => d.IdPostre == id);
            if (tienePedidos)
            {
                return ServiceResult.Fail(
                    StatusCodes.Status409Conflict,
                    "No se puede eliminar el postre porque tiene pedidos históricos asociados.");
            }

            _context.Postres.Remove(postre);
            await _context.SaveChangesAsync();

            return ServiceResult.Ok(StatusCodes.Status204NoContent);
        }

        private static string? NormalizarTextoOpcional(string? valor) =>
            string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

        private static PostreResponseDTO MapearAResponse(Postres postre, string categoriaNombre) =>
            new()
            {
                Id = postre.IdPostre,
                Nombre = postre.Postre,
                Descripcion = postre.Descripcion,
                Precio = postre.PrecioActual,
                ImagenUrl = postre.ImagenUrl,
                EsPersonalizable = postre.EsPersonalizable,
                Activo = postre.Activo,
                IdCategoria = postre.IdCategoria,
                CategoriaNombre = categoriaNombre
            };
    }
}
