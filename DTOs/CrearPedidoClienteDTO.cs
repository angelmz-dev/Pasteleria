using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class CrearPedidoClienteDTO
    {
        [Required(ErrorMessage = "La fecha de entrega es obligatoria.")]
        public DateTime FechaEntrega { get; set; }

        [MaxLength(120, ErrorMessage = "El nombre del cliente no puede superar los 120 caracteres.")]
        public string? NombreCliente { get; set; }

        [MaxLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres.")]
        public string? TelefonoCliente { get; set; }

        [MaxLength(500, ErrorMessage = "Las notas no pueden superar los 500 caracteres.")]
        public string? Notas { get; set; }

        [Required(ErrorMessage = "Debe incluir al menos un producto en el pedido.")]
        [MinLength(1, ErrorMessage = "El pedido debe contener al menos un producto.")]
        public List<ItemPedidoRequestDTO> Items { get; set; } = new();
    }
}

