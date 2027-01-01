using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class RegistrarAnticipoPedidoDTO
    {
        [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "El anticipo no puede ser negativo.")]
        public decimal Anticipo { get; set; }
    }
}

