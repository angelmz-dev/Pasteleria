using Pasteleria.DTOs;

namespace Pasteleria.Interfaces
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaResponseDTO>> ObtenerTodasAsync();
        Task<CategoriaResponseDTO?> ObtenerPorIdAsync(int id);
        Task<ServiceResult<CategoriaResponseDTO>> CrearAsync(CategoriaRequestDTO dto);
        Task<ServiceResult<CategoriaResponseDTO>> ActualizarAsync(int id, CategoriaRequestDTO dto);
        Task<ServiceResult> EliminarAsync(int id);
    }
}

