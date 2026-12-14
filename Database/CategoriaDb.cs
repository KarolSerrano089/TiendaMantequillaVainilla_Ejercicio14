using System.Data;
using System.Data.SQLite;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Database
{
    public class CategoriaDb
    {
        public static List<Categoria> ObtenerTodas()
        {
            DataTable tabla = Db.Consultar("SELECT Id, Nombre FROM Categorias ORDER BY Nombre");
            List<Categoria> lista = new List<Categoria>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(new Categoria
                {
                    Id = Convert.ToInt32(fila["Id"]),
                    Nombre = fila["Nombre"].ToString()
                });
            }
            return lista;
        }

        public static void Insertar(Categoria categoria)
        {
            string sql = "INSERT INTO Categorias (Nombre) VALUES (@nombre);";
            Db.Ejecutar(sql, new SQLiteParameter("@nombre", categoria.Nombre));
        }

        public static void Actualizar(Categoria categoria)
        {
            string sql = "UPDATE Categorias SET Nombre = @nombre WHERE Id = @id;";
            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", categoria.Nombre),
                new SQLiteParameter("@id", categoria.Id));
        }
    }
}