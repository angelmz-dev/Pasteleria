using Microsoft.EntityFrameworkCore;
using Pasteleria.Data;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Pasteleria.Services
{
    public class PostreService: IPostreService
    {
        private readonly PasteleriaContext _context;
        public PostreService(PasteleriaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PostreResponseDTO>> ObtenerTodosAsync()
        {
            return await _context.Postres
                .AsNoTracking() // Desactiva el Change Tracker: optimización crítica para lecturas
                .Include(p => p.Categorias) // Trae los datos de la tabla relacionada Categorias
                .Select(p => new PostreResponseDTO
                {
                    Id = p.IdPostre,                                   // Mapeo IdPostre -> Id
                    Nombre = p.Postre,                                 // Mapeo Postre -> Nombre
                    Precio = p.PrecioActual,                           // Mapeo PrecioActual -> Precio
                    CategoriaNombre = p.Categorias != null ? p.Categorias.NombreCategoria : "General"
                })
                .ToListAsync();
        }
    }
}
