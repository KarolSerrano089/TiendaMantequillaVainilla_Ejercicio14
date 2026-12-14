using System.Data;
using System.Data.SQLite;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Database
{
    public class ArticuloDb
    {
        // Artículos filtrados por texto del nombre y, opcionalmente, por categoría
        public static List<Articulo> Buscar(string texto, int? categoriaId)
        {
            string sql = @"SELECT a.Id, a.Nombre, a.Descripcion, a.Precio, a.Stock, a.Icono, a.CategoriaId, c.Nombre AS CategoriaNombre
                           FROM Articulos a
                           INNER JOIN Categorias c ON c.Id = a.CategoriaId
                           WHERE a.Nombre LIKE @texto AND (@categoria IS NULL OR a.CategoriaId = @categoria)
                           ORDER BY c.Nombre, a.Nombre";

            DataTable tabla = Db.Consultar(sql,
                new SQLiteParameter("@texto", "%" + texto + "%"),
                new SQLiteParameter("@categoria", categoriaId.HasValue ? (object)categoriaId.Value : DBNull.Value));

            List<Articulo> lista = new List<Articulo>();
            foreach (DataRow fila in tabla.Rows)
                lista.Add(DesdeFila(fila));
            return lista;
        }

        public static void Insertar(Articulo articulo)
        {
            string sql = "INSERT INTO Articulos (Nombre, Descripcion, Precio, Stock, Icono, CategoriaId) VALUES (@nombre, @descripcion, @precio, @stock, @icono, @categoria)";
            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", articulo.Nombre),
                new SQLiteParameter("@descripcion", articulo.Descripcion),
                new SQLiteParameter("@precio", (double)articulo.Precio),
                new SQLiteParameter("@stock", articulo.Stock),
                new SQLiteParameter("@categoria", articulo.CategoriaId));
        }

        public static void Actualizar(Articulo articulo)
        {
            string sql = "UPDATE Articulos SET Nombre = @nombre, Descripcion = @descripcion, Precio = @precio, Stock = @stock, Icono = @icono, CategoriaId = @categoria WHERE Id = @id";
            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", articulo.Nombre),
                new SQLiteParameter("@descripcion", articulo.Descripcion),
                new SQLiteParameter("@precio", (double)articulo.Precio),
                new SQLiteParameter("@stock", articulo.Stock),
                new SQLiteParameter("@categoria", articulo.CategoriaId),
                new SQLiteParameter("@id", articulo.Id));
        }

        public static void Eliminar(int idArticulo)
        {
            string sql = "DELETE FROM Articulos WHERE Id = @id";
            Db.Ejecutar(sql, new SQLiteParameter("@id", idArticulo));
        }

        private static Articulo DesdeFila(DataRow fila)
        {
            return new Articulo
            {
                Id = Convert.ToInt32(fila["Id"]),               // SQLite devuelve long (Int64)
                Nombre = fila["Nombre"].ToString(),
                Descripcion = fila["Descripcion"].ToString(),
                Precio = Convert.ToDecimal(fila["Precio"]),
                Stock = Convert.ToInt32(fila["Stock"]),
                CategoriaId = Convert.ToInt32(fila["CategoriaId"]),
                CategoriaNombre = fila["CategoriaNombre"].ToString()
            };
        }
    }
}
