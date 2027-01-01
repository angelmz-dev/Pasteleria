using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class ItemPedidoRequestDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "El ID del postre debe ser mayor a 0.")]
        public int IdPostre { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }

        [MaxLength(300, ErrorMessage = "Las notas de personalización no pueden superar los 300 caracteres.")]
        public string? NotasPersonalizacion { get; set; }
    }
}

