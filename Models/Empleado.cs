namespace TiendaMantequillaVainilla.Models
{
    // Persona que trabaja en la tienda e inicia sesión
    public class Empleado
    {
        public int Id { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public string Nombre { get; set; }
        public bool EsAdmin { get; set; }
        public bool Activo { get; set; }
    }
}
