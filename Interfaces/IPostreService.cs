using Pasteleria.DTOs;

namespace Pasteleria.Interfaces
{
    public interface IPostreService
    {
        Task<IEnumerable<PostreResponseDTO>> ObtenerTodosAsync();
        Task<IEnumerable<PostreResponseDTO>> ObtenerTodosAdminAsync();
        Task<PostreResponseDTO?> ObtenerPorIdAsync(int id, bool incluirInactivos = false);
        Task<ServiceResult<PostreResponseDTO>> CrearAsync(PostreRequestDTO dto);
        Task<ServiceResult<PostreResponseDTO>> ActualizarAsync(int id, PostreRequestDTO dto);
        Task<ServiceResult<PostreResponseDTO>> CambiarEstadoAsync(int id, bool activo);
        Task<ServiceResult> EliminarAsync(int id);
    }
}
