using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pasteleria.Models
{
    public class Postres
    {
        [Key]
        public int IdPostre { get; set; }

        public string Postre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioActual { get; set; }

        [MaxLength(500)]
        public string? ImagenUrl { get; set; }

        public bool EsPersonalizable { get; set; } = false;

        public bool Activo { get; set; } = true;

        public int IdCategoria { get; set; }

        [ForeignKey("IdCategoria")]
        public Categorias? Categorias { get; set; }
    }
}
