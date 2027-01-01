using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class CrearPedidoAdminDTO
    {
        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "El nombre del cliente debe tener entre 2 y 120 caracteres.")]
        public string NombreCliente { get; set; } = string.Empty;

        [MaxLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres.")]
        public string? TelefonoCliente { get; set; }

        [Required(ErrorMessage = "El canal de origen es obligatorio.")]
        [MaxLength(30, ErrorMessage = "El canal de origen no puede superar los 30 caracteres.")]
        public string CanalOrigen { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de entrega es obligatoria.")]
        public DateTime FechaEntrega { get; set; }

        [Range(typeof(decimal), "0", "999999999999.99", ErrorMessage = "El anticipo no puede ser negativo.")]
        public decimal Anticipo { get; set; } = 0m;

        [MaxLength(500, ErrorMessage = "Las notas no pueden superar los 500 caracteres.")]
        public string? Notas { get; set; }

        [Required(ErrorMessage = "Debe incluir al menos un producto en el pedido.")]
        [MinLength(1, ErrorMessage = "El pedido debe contener al menos un producto.")]
        public List<ItemPedidoRequestDTO> Items { get; set; } = new();
    }
}

