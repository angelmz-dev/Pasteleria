namespace Pasteleria.DTOs
{
    public class PedidoResponseDTO
    {
        public int Id { get; set; }
        public int? IdUsuario { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string? TelefonoCliente { get; set; }
        public string CanalOrigen { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaEntrega { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public decimal Anticipo { get; set; }
        public decimal SaldoPendiente { get; set; }
        public string? Notas { get; set; }
        public List<DetallePedidoResponseDTO> Detalles { get; set; } = new();
    }
}

