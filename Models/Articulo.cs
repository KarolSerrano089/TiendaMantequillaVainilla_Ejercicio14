namespace TiendaMantequillaVainilla.Models
{
    // Producto a la venta en la tienda
    public class Articulo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; }

        // Texto que se muestra en la tarjeta del artículo
        public string StockTexto => Stock == 0 ? "Agotado" : "Stock: " + Stock;
    }
}
