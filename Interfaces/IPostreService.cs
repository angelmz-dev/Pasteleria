using Pasteleria.DTOs;

namespace Pasteleria.Interfaces
{
    public interface IPostreService
    {
        Task<IEnumerable<PostreResponseDTO>> ObtenerTodosAsync();
        Task<PostreResponseDTO?> ObtenerPorIdAsync(int id);
        Task<ServiceResult<PostreResponseDTO>> CrearAsync(PostreRequestDTO dto);
        Task<ServiceResult<PostreResponseDTO>> ActualizarAsync(int id, PostreRequestDTO dto);
        Task<ServiceResult> EliminarAsync(int id);
    }
}
