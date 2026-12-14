namespace TiendaMantequillaVainilla.Models
{
    // Una línea del pedido que se está preparando (artículo + cantidad)
    public class LineaCarrito
    {
        public Articulo Articulo { get; set; }
        public int Cantidad { get; set; }
        public string Nombre => Articulo.Nombre;
        public decimal Subtotal => Articulo.Precio * Cantidad;
    }
}
