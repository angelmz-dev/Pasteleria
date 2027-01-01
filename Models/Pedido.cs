using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pasteleria.Models
{
    public class Pedido
    {
        [Key]
        public int IdPedido { get; set; }

        public int? IdUsuario { get; set; }

        [Required]
        [MaxLength(120)]
        public string NombreCliente { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? TelefonoCliente { get; set; }

        [Required]
        [MaxLength(30)]
        public string CanalOrigen { get; set; } = CanalesOrigen.Web;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public DateTime FechaEntrega { get; set; }

        [Required]
        [MaxLength(30)]
        public string Estado { get; set; } = EstadosPedido.Pendiente;

        public decimal Total { get; set; }

        public decimal Anticipo { get; set; } = 0m;

        [MaxLength(500)]
        public string? Notas { get; set; }

        [ForeignKey(nameof(IdUsuario))]
        public Usuarios? Usuario { get; set; }

        public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }
}

