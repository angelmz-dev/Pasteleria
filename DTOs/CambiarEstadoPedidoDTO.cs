using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class CambiarEstadoPedidoDTO
    {
        [Required(ErrorMessage = "El nuevo estado es obligatorio.")]
        public string Estado { get; set; } = string.Empty;
    }
}

