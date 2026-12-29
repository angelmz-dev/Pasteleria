namespace Pasteleria.DTOs
{
    public class PostreResponseDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string? ImagenUrl { get; set; }
        public bool EsPersonalizable { get; set; }
        public bool Activo { get; set; }
        public int IdCategoria { get; set; }
        public string CategoriaNombre { get; set; } = "General";
    }
}
