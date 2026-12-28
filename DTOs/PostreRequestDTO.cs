using System.ComponentModel.DataAnnotations;

namespace Pasteleria.DTOs
{
    public class PostreRequestDTO : IValidatableObject
    {
        [Required(ErrorMessage = "El nombre del postre es obligatorio.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
        public string? Descripcion { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        [MaxLength(500, ErrorMessage = "La URL de imagen no puede superar los 500 caracteres.")]
        public string? ImagenUrl { get; set; }

        public bool EsPersonalizable { get; set; } = false;

        public bool Activo { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
        public int IdCategoria { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(ImagenUrl))
            {
                var urlLimpia = ImagenUrl.Trim();
                bool esUrlValida = Uri.TryCreate(urlLimpia, UriKind.Absolute, out var uri) &&
                                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

                if (!esUrlValida)
                {
                    yield return new ValidationResult(
                        "La URL de imagen debe ser una dirección http o https válida.",
                        new[] { nameof(ImagenUrl) });
                }
            }
        }
    }
}
