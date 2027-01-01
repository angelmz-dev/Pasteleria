using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Pasteleria.Data;
using Pasteleria.DTOs;
using Pasteleria.Interfaces;
using Pasteleria.Models;

namespace Pasteleria.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly PasteleriaContext _context;

        public PedidoService(PasteleriaContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult<PedidoResponseDTO>> CrearPedidoClienteAsync(
            CrearPedidoClienteDTO dto,
            int? idUsuario,
            string? correoUsuario)
        {
            var usuario = await ResolverUsuarioAsync(idUsuario, correoUsuario);
            if (usuario == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status401Unauthorized,
                    "Usuario no encontrado.");
            }

            if (dto.FechaEntrega == default)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "La fecha de entrega es obligatoria.");
            }

            if (!EsFechaEntregaClienteValida(dto.FechaEntrega))
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "La fecha de entrega debe ser posterior a la fecha y hora actual.");
            }

            var preparacion = await PrepararDetallesYTotalAsync(dto.Items);
            if (!preparacion.Exito)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    preparacion.StatusCode,
                    preparacion.Error!);
            }

            var (detalles, total, postresDb) = preparacion.Data;
            var nombreCliente = string.IsNullOrWhiteSpace(dto.NombreCliente)
                ? usuario.Correo.Trim()
                : dto.NombreCliente.Trim();

            if (nombreCliente.Length > 120)
            {
                nombreCliente = nombreCliente[..120];
            }

            var nuevoPedido = new Pedido
            {
                IdUsuario = usuario.IdUsuario,
                NombreCliente = nombreCliente,
                TelefonoCliente = NormalizarTextoOpcional(dto.TelefonoCliente),
                CanalOrigen = CanalesOrigen.Web,
                FechaCreacion = DateTime.UtcNow,
                FechaEntrega = dto.FechaEntrega,
                Estado = EstadosPedido.Pendiente,
                Total = total,
                Anticipo = 0m,
                Notas = NormalizarTextoOpcional(dto.Notas),
                Detalles = detalles
            };

            _context.Pedidos.Add(nuevoPedido);
            await _context.SaveChangesAsync();

            return ServiceResult<PedidoResponseDTO>.Created(MapearAResponse(nuevoPedido, postresDb));
        }

        public async Task<ServiceResult<PedidoResponseDTO>> CrearPedidoAdminAsync(CrearPedidoAdminDTO dto)
        {
            var nombreCliente = dto.NombreCliente.Trim();
            if (string.IsNullOrWhiteSpace(nombreCliente))
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El nombre del cliente es obligatorio.");
            }

            var canalNormalizado = CanalesOrigen.Normalizar(dto.CanalOrigen);
            if (canalNormalizado == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Canal de origen inválido '{dto.CanalOrigen}'. Valores permitidos: {string.Join(", ", CanalesOrigen.Todos)}.");
            }

            if (dto.FechaEntrega == default)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "La fecha de entrega es obligatoria.");
            }

            if (!EsFechaEntregaAdminValida(dto.FechaEntrega))
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "La fecha de entrega no puede ser anterior al día actual.");
            }

            if (dto.Anticipo < 0m)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El anticipo no puede ser negativo.");
            }

            var preparacion = await PrepararDetallesYTotalAsync(dto.Items);
            if (!preparacion.Exito)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    preparacion.StatusCode,
                    preparacion.Error!);
            }

            var (detalles, total, postresDb) = preparacion.Data;

            if (dto.Anticipo > total)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"El anticipo ({dto.Anticipo:F2}) no puede superar el total del pedido ({total:F2}).");
            }

            var nuevoPedido = new Pedido
            {
                IdUsuario = null,
                NombreCliente = nombreCliente,
                TelefonoCliente = NormalizarTextoOpcional(dto.TelefonoCliente),
                CanalOrigen = canalNormalizado,
                FechaCreacion = DateTime.UtcNow,
                FechaEntrega = dto.FechaEntrega,
                Estado = EstadosPedido.Pendiente,
                Total = total,
                Anticipo = dto.Anticipo,
                Notas = NormalizarTextoOpcional(dto.Notas),
                Detalles = detalles
            };

            _context.Pedidos.Add(nuevoPedido);
            await _context.SaveChangesAsync();

            return ServiceResult<PedidoResponseDTO>.Created(MapearAResponse(nuevoPedido, postresDb));
        }

        public async Task<ServiceResult<IEnumerable<PedidoResponseDTO>>> ObtenerMiosAsync(
            int? idUsuario,
            string? correoUsuario)
        {
            var usuario = await ResolverUsuarioAsync(idUsuario, correoUsuario);
            if (usuario == null)
            {
                return ServiceResult<IEnumerable<PedidoResponseDTO>>.Fail(
                    StatusCodes.Status401Unauthorized,
                    "Usuario no encontrado.");
            }

            var pedidos = await _context.Pedidos
                .AsNoTracking()
                .Where(p => p.IdUsuario == usuario.IdUsuario)
                .OrderByDescending(p => p.FechaCreacion)
                .ThenByDescending(p => p.IdPedido)
                .Select(p => new PedidoResponseDTO
                {
                    Id = p.IdPedido,
                    IdUsuario = p.IdUsuario,
                    NombreCliente = p.NombreCliente,
                    TelefonoCliente = p.TelefonoCliente,
                    CanalOrigen = p.CanalOrigen,
                    FechaCreacion = p.FechaCreacion,
                    FechaEntrega = p.FechaEntrega,
                    Estado = p.Estado,
                    Total = p.Total,
                    Anticipo = p.Anticipo,
                    SaldoPendiente = p.Total - p.Anticipo,
                    Notas = p.Notas,
                    Detalles = p.Detalles
                        .OrderBy(d => d.IdDetallePedido)
                        .Select(d => new DetallePedidoResponseDTO
                        {
                            Id = d.IdDetallePedido,
                            IdPostre = d.IdPostre,
                            NombrePostre = d.Postre.Postre,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario,
                            Subtotal = d.PrecioUnitario * d.Cantidad,
                            NotasPersonalizacion = d.NotasPersonalizacion
                        })
                        .ToList()
                })
                .ToListAsync();

            return ServiceResult<IEnumerable<PedidoResponseDTO>>.Ok(pedidos);
        }

        public async Task<ServiceResult<IEnumerable<PedidoResponseDTO>>> ObtenerAgendaAdminAsync(
            string? estado,
            string? canal,
            DateTime? desde,
            DateTime? hasta)
        {
            string? estadoNormalizado = null;
            if (!string.IsNullOrWhiteSpace(estado))
            {
                estadoNormalizado = EstadosPedido.Normalizar(estado);
                if (estadoNormalizado == null)
                {
                    return ServiceResult<IEnumerable<PedidoResponseDTO>>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Estado inválido '{estado}'. Valores permitidos: {string.Join(", ", EstadosPedido.Todos)}.");
                }
            }

            string? canalNormalizado = null;
            if (!string.IsNullOrWhiteSpace(canal))
            {
                canalNormalizado = CanalesOrigen.Normalizar(canal);
                if (canalNormalizado == null)
                {
                    return ServiceResult<IEnumerable<PedidoResponseDTO>>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Canal de origen inválido '{canal}'. Valores permitidos: {string.Join(", ", CanalesOrigen.Todos)}.");
                }
            }

            if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
            {
                return ServiceResult<IEnumerable<PedidoResponseDTO>>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El parámetro 'desde' no puede ser mayor que el parámetro 'hasta'.");
            }

            var query = _context.Pedidos.AsNoTracking().AsQueryable();

            if (estadoNormalizado != null)
            {
                query = query.Where(p => p.Estado == estadoNormalizado);
            }

            if (canalNormalizado != null)
            {
                query = query.Where(p => p.CanalOrigen == canalNormalizado);
            }

            if (desde.HasValue)
            {
                query = query.Where(p => p.FechaEntrega >= desde.Value);
            }

            if (hasta.HasValue)
            {
                if (hasta.Value.TimeOfDay == TimeSpan.Zero)
                {
                    var finDiaExclusivo = hasta.Value.Date.AddDays(1);
                    query = query.Where(p => p.FechaEntrega < finDiaExclusivo);
                }
                else
                {
                    query = query.Where(p => p.FechaEntrega <= hasta.Value);
                }
            }

            var agenda = await query
                .OrderBy(p => p.FechaEntrega)
                .ThenBy(p => p.IdPedido)
                .Select(p => new PedidoResponseDTO
                {
                    Id = p.IdPedido,
                    IdUsuario = p.IdUsuario,
                    NombreCliente = p.NombreCliente,
                    TelefonoCliente = p.TelefonoCliente,
                    CanalOrigen = p.CanalOrigen,
                    FechaCreacion = p.FechaCreacion,
                    FechaEntrega = p.FechaEntrega,
                    Estado = p.Estado,
                    Total = p.Total,
                    Anticipo = p.Anticipo,
                    SaldoPendiente = p.Total - p.Anticipo,
                    Notas = p.Notas,
                    Detalles = p.Detalles
                        .OrderBy(d => d.IdDetallePedido)
                        .Select(d => new DetallePedidoResponseDTO
                        {
                            Id = d.IdDetallePedido,
                            IdPostre = d.IdPostre,
                            NombrePostre = d.Postre.Postre,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario,
                            Subtotal = d.PrecioUnitario * d.Cantidad,
                            NotasPersonalizacion = d.NotasPersonalizacion
                        })
                        .ToList()
                })
                .ToListAsync();

            return ServiceResult<IEnumerable<PedidoResponseDTO>>.Ok(agenda);
        }

        public async Task<ServiceResult<PedidoResponseDTO>> ObtenerPorIdAsync(
            int id,
            int? idUsuario,
            string? correoUsuario,
            bool esAdmin)
        {
            var pedido = await _context.Pedidos
                .AsNoTracking()
                .Where(p => p.IdPedido == id)
                .Select(p => new PedidoResponseDTO
                {
                    Id = p.IdPedido,
                    IdUsuario = p.IdUsuario,
                    NombreCliente = p.NombreCliente,
                    TelefonoCliente = p.TelefonoCliente,
                    CanalOrigen = p.CanalOrigen,
                    FechaCreacion = p.FechaCreacion,
                    FechaEntrega = p.FechaEntrega,
                    Estado = p.Estado,
                    Total = p.Total,
                    Anticipo = p.Anticipo,
                    SaldoPendiente = p.Total - p.Anticipo,
                    Notas = p.Notas,
                    Detalles = p.Detalles
                        .OrderBy(d => d.IdDetallePedido)
                        .Select(d => new DetallePedidoResponseDTO
                        {
                            Id = d.IdDetallePedido,
                            IdPostre = d.IdPostre,
                            NombrePostre = d.Postre.Postre,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario,
                            Subtotal = d.PrecioUnitario * d.Cantidad,
                            NotasPersonalizacion = d.NotasPersonalizacion
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (pedido == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el pedido con ID {id}.");
            }

            if (!esAdmin)
            {
                var usuario = await ResolverUsuarioAsync(idUsuario, correoUsuario);
                if (usuario == null)
                {
                    return ServiceResult<PedidoResponseDTO>.Fail(
                        StatusCodes.Status401Unauthorized,
                        "Usuario no encontrado.");
                }

                if (pedido.IdUsuario != usuario.IdUsuario)
                {
                    return ServiceResult<PedidoResponseDTO>.Fail(
                        StatusCodes.Status403Forbidden,
                        "No tienes permiso para consultar este pedido.");
                }
            }

            return ServiceResult<PedidoResponseDTO>.Ok(pedido);
        }

        public async Task<ServiceResult<PedidoResponseDTO>> CancelarPorClienteAsync(
            int id,
            int? idUsuario,
            string? correoUsuario)
        {
            var usuario = await ResolverUsuarioAsync(idUsuario, correoUsuario);
            if (usuario == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status401Unauthorized,
                    "Usuario no encontrado.");
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Postre)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el pedido con ID {id}.");
            }

            if (pedido.IdUsuario != usuario.IdUsuario)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status403Forbidden,
                    "No tienes permiso para cancelar este pedido.");
            }

            if (!pedido.Estado.Equals(EstadosPedido.Pendiente, StringComparison.OrdinalIgnoreCase))
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status409Conflict,
                    $"No se puede cancelar el pedido porque ya se encuentra en estado '{pedido.Estado}'. Solo se permiten cancelaciones de cliente en estado '{EstadosPedido.Pendiente}'.");
            }

            pedido.Estado = EstadosPedido.Cancelado;
            await _context.SaveChangesAsync();

            return ServiceResult<PedidoResponseDTO>.Ok(MapearAResponse(pedido));
        }

        public async Task<ServiceResult<PedidoResponseDTO>> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            var estadoNormalizado = EstadosPedido.Normalizar(nuevoEstado);
            if (estadoNormalizado == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Estado inválido '{nuevoEstado}'. Valores permitidos: {string.Join(", ", EstadosPedido.Todos)}.");
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Postre)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el pedido con ID {id}.");
            }

            if (!EstadosPedido.EsTransicionValida(pedido.Estado, estadoNormalizado))
            {
                var permitidas = EstadosPedido.ObtenerTransicionesPermitidas(pedido.Estado);
                var mensaje = permitidas.Count == 0
                    ? $"El pedido se encuentra en estado final '{pedido.Estado}' y no permite más transiciones."
                    : $"Transición no permitida de '{pedido.Estado}' a '{estadoNormalizado}'. Desde '{pedido.Estado}' solo puede avanzar a: {string.Join(", ", permitidas)}.";

                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status409Conflict,
                    mensaje);
            }

            pedido.Estado = estadoNormalizado;
            await _context.SaveChangesAsync();

            return ServiceResult<PedidoResponseDTO>.Ok(MapearAResponse(pedido));
        }

        public async Task<ServiceResult<PedidoResponseDTO>> RegistrarAnticipoAsync(int id, decimal anticipo)
        {
            if (anticipo < 0m)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El anticipo no puede ser negativo.");
            }

            var pedido = await _context.Pedidos
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Postre)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status404NotFound,
                    $"No se encontró el pedido con ID {id}.");
            }

            if (pedido.Estado.Equals(EstadosPedido.Cancelado, StringComparison.OrdinalIgnoreCase))
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status409Conflict,
                    "No se puede modificar el anticipo de un pedido cancelado.");
            }

            if (anticipo > pedido.Total)
            {
                return ServiceResult<PedidoResponseDTO>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"El anticipo ({anticipo:F2}) no puede superar el total del pedido ({pedido.Total:F2}).");
            }

            pedido.Anticipo = anticipo;
            await _context.SaveChangesAsync();

            return ServiceResult<PedidoResponseDTO>.Ok(MapearAResponse(pedido));
        }

        private async Task<Usuarios?> ResolverUsuarioAsync(int? idUsuario, string? correoUsuario)
        {
            Usuarios? usuario = null;

            if (idUsuario.HasValue)
            {
                usuario = await _context.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario.Value);
            }

            if (usuario == null && !string.IsNullOrWhiteSpace(correoUsuario))
            {
                var correoNormalizado = correoUsuario.Trim().ToLowerInvariant();
                usuario = await _context.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Correo.ToLower() == correoNormalizado);
            }

            return usuario;
        }

        private async Task<ServiceResult<(List<DetallePedido> Detalles, decimal Total, Dictionary<int, Postres> PostresDb)>> PrepararDetallesYTotalAsync(
            List<ItemPedidoRequestDTO>? items)
        {
            if (items == null || items.Count == 0)
            {
                return ServiceResult<(List<DetallePedido>, decimal, Dictionary<int, Postres>)>.Fail(
                    StatusCodes.Status400BadRequest,
                    "El pedido debe contener al menos un producto.");
            }

            foreach (var item in items)
            {
                if (item.IdPostre <= 0)
                {
                    return ServiceResult<(List<DetallePedido>, decimal, Dictionary<int, Postres>)>.Fail(
                        StatusCodes.Status400BadRequest,
                        "El ID del postre debe ser mayor a 0.");
                }

                if (item.Cantidad <= 0)
                {
                    return ServiceResult<(List<DetallePedido>, decimal, Dictionary<int, Postres>)>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"La cantidad para el postre con ID {item.IdPostre} debe ser mayor a 0.");
                }
            }

            var idsPostres = items.Select(i => i.IdPostre).Distinct().ToList();
            var postresDb = await _context.Postres
                .AsNoTracking()
                .Where(p => idsPostres.Contains(p.IdPostre))
                .ToDictionaryAsync(p => p.IdPostre);

            decimal total = 0m;
            var detalles = new List<DetallePedido>(items.Count);

            foreach (var item in items)
            {
                if (!postresDb.TryGetValue(item.IdPostre, out var postreDb))
                {
                    return ServiceResult<(List<DetallePedido>, decimal, Dictionary<int, Postres>)>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"El postre con ID {item.IdPostre} no existe.");
                }

                if (!postreDb.Activo)
                {
                    return ServiceResult<(List<DetallePedido>, decimal, Dictionary<int, Postres>)>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"El postre '{postreDb.Postre}' no está disponible actualmente.");
                }

                total += postreDb.PrecioActual * item.Cantidad;

                detalles.Add(new DetallePedido
                {
                    IdPostre = postreDb.IdPostre,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = postreDb.PrecioActual,
                    NotasPersonalizacion = NormalizarTextoOpcional(item.NotasPersonalizacion)
                });
            }

            return ServiceResult<(List<DetallePedido>, decimal, Dictionary<int, Postres>)>.Ok((detalles, total, postresDb));
        }

        private static bool EsFechaEntregaClienteValida(DateTime fechaEntrega)
        {
            return fechaEntrega.Kind switch
            {
                DateTimeKind.Utc => fechaEntrega > DateTime.UtcNow,
                DateTimeKind.Local => fechaEntrega.ToUniversalTime() > DateTime.UtcNow,
                _ => fechaEntrega > DateTime.Now
            };
        }

        private static bool EsFechaEntregaAdminValida(DateTime fechaEntrega)
        {
            return fechaEntrega.Kind switch
            {
                DateTimeKind.Utc => fechaEntrega.Date >= DateTime.UtcNow.Date,
                DateTimeKind.Local => fechaEntrega.Date >= DateTime.Today,
                _ => fechaEntrega.Date >= DateTime.Today
            };
        }

        private static string? NormalizarTextoOpcional(string? valor) =>
            string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

        private static PedidoResponseDTO MapearAResponse(Pedido pedido, Dictionary<int, Postres>? postresDb = null)
        {
            return new PedidoResponseDTO
            {
                Id = pedido.IdPedido,
                IdUsuario = pedido.IdUsuario,
                NombreCliente = pedido.NombreCliente,
                TelefonoCliente = pedido.TelefonoCliente,
                CanalOrigen = pedido.CanalOrigen,
                FechaCreacion = pedido.FechaCreacion,
                FechaEntrega = pedido.FechaEntrega,
                Estado = pedido.Estado,
                Total = pedido.Total,
                Anticipo = pedido.Anticipo,
                SaldoPendiente = pedido.Total - pedido.Anticipo,
                Notas = pedido.Notas,
                Detalles = pedido.Detalles
                    .OrderBy(d => d.IdDetallePedido)
                    .Select(d =>
                    {
                        var nombrePostre = d.Postre?.Postre
                            ?? (postresDb != null && postresDb.TryGetValue(d.IdPostre, out var postre)
                                ? postre.Postre
                                : string.Empty);

                        return new DetallePedidoResponseDTO
                        {
                            Id = d.IdDetallePedido,
                            IdPostre = d.IdPostre,
                            NombrePostre = nombrePostre,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario,
                            Subtotal = d.PrecioUnitario * d.Cantidad,
                            NotasPersonalizacion = d.NotasPersonalizacion
                        };
                    })
                    .ToList()
            };
        }
    }
}

