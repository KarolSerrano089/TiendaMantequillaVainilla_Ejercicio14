using System.Data.SQLite;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Database
{
    public class VentaDb
    {
        // Registra una venta completa: descuenta el stock y guarda la venta con sus líneas.
        // Todo ocurre en una transacción: si algo falla, no se guarda nada.
        public static int Registrar(int empleadoId, string metodoPago, string servicio, decimal recargo, List<LineaCarrito> lineas)
        {
            decimal total = lineas.Sum(l => l.Subtotal) + recargo;

            using (SQLiteConnection con = Db.Abrir())
            using (SQLiteTransaction tx = con.BeginTransaction())
            {
                // 1) Descontar stock (si no hay suficiente, se cancela toda la venta)
                string sqlStock = "UPDATE Articulos SET Stock = Stock - @cantidad WHERE Id = @id AND Stock >= @cantidad";
                foreach (LineaCarrito linea in lineas)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand(sqlStock, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@cantidad", linea.Cantidad);
                        cmd.Parameters.AddWithValue("@id", linea.Articulo.Id);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("No hay stock suficiente de " + linea.Articulo.Nombre + ".");
                    }
                }

                // 2) Guardar la venta
                string sqlVenta = "INSERT INTO Ventas (Fecha, EmpleadoId, Servicio, MetodoPago, Recargo, Total) VALUES (@fecha, @empleado, @servicio, @pago, @recargo, @total)";
                long idVenta;
                using (SQLiteCommand cmd = new SQLiteCommand(sqlVenta, con, tx))
                {
                    cmd.Parameters.AddWithValue("@fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@empleado", empleadoId);
                    cmd.Parameters.AddWithValue("@servicio", servicio);
                    cmd.Parameters.AddWithValue("@pago", metodoPago);
                    cmd.Parameters.AddWithValue("@recargo", (double)recargo);
                    cmd.Parameters.AddWithValue("@total", (double)total);
                    cmd.ExecuteNonQuery();
                    idVenta = con.LastInsertRowId;
                }

                // 3) Guardar cada línea de la venta
                string sqlLinea = "INSERT INTO LineasVenta (VentaId, ArticuloId, Cantidad, PrecioUnitario) VALUES (@venta, @articulo, @cantidad, @precio)";
                foreach (LineaCarrito linea in lineas)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand(sqlLinea, con, tx))
                    {
                        cmd.Parameters.AddWithValue("@venta", idVenta);
                        cmd.Parameters.AddWithValue("@articulo", linea.Articulo.Id);
                        cmd.Parameters.AddWithValue("@cantidad", linea.Cantidad);
                        cmd.Parameters.AddWithValue("@precio", (double)linea.Articulo.Precio);
                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return (int)idVenta;
            }
        }
    }
}
