namespace Pasteleria.DTOs
{
    public class DetallePedidoResponseDTO
    {
        public int Id { get; set; }
        public int IdPostre { get; set; }
        public string NombrePostre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string? NotasPersonalizacion { get; set; }
    }
}

