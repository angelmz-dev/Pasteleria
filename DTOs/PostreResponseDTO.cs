namespace Pasteleria.DTOs
{
    public class PostreResponseDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int IdCategoria { get; set; }
        public string CategoriaNombre { get; set; } = "General";
    }
}
