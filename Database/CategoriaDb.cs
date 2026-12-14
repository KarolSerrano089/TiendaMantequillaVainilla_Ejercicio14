using System.Data;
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
    }
}
