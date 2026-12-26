using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class PostreRequestDTO
    {
        [Required(ErrorMessage = "El nombre del postre es obligatorio.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
        public int IdCategoria { get; set; }
    }
}

