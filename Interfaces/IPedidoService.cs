using Pasteleria.DTOs;

namespace Pasteleria.Interfaces
{
    public interface IPedidoService
    {
        Task<ServiceResult<PedidoResponseDTO>> CrearPedidoClienteAsync(
            CrearPedidoClienteDTO dto,
            int? idUsuario,
            string? correoUsuario);

        Task<ServiceResult<PedidoResponseDTO>> CrearPedidoAdminAsync(CrearPedidoAdminDTO dto);

        Task<ServiceResult<IEnumerable<PedidoResponseDTO>>> ObtenerMiosAsync(
            int? idUsuario,
            string? correoUsuario);

        Task<ServiceResult<IEnumerable<PedidoResponseDTO>>> ObtenerAgendaAdminAsync(
            string? estado,
            string? canal,
            DateTime? desde,
            DateTime? hasta);

        Task<ServiceResult<PedidoResponseDTO>> ObtenerPorIdAsync(
            int id,
            int? idUsuario,
            string? correoUsuario,
            bool esAdmin);

        Task<ServiceResult<PedidoResponseDTO>> CancelarPorClienteAsync(
            int id,
            int? idUsuario,
            string? correoUsuario);

        Task<ServiceResult<PedidoResponseDTO>> CambiarEstadoAsync(int id, string nuevoEstado);

        Task<ServiceResult<PedidoResponseDTO>> RegistrarAnticipoAsync(int id, decimal anticipo);
    }
}

