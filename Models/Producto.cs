namespace AcaiShop.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty; // Ej: Bowl, Batido, Topping
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}