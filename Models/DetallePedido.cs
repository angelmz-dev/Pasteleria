using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pasteleria.Models
{
    public class DetallePedido
    {
        [Key]
        public int IdDetallePedido { get; set; }

        public int IdPedido { get; set; }

        public int IdPostre { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        [MaxLength(300)]
        public string? NotasPersonalizacion { get; set; }

        [ForeignKey(nameof(IdPedido))]
        public Pedido Pedido { get; set; } = null!;

        [ForeignKey(nameof(IdPostre))]
        public Postres Postre { get; set; } = null!;
    }
}

