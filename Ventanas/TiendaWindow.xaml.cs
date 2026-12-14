using System.Data.SQLite;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using TiendaMantequillaVainilla.Database;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Ventanas
{
    public partial class TiendaWindow : Window
    {
        private readonly Empleado _empleado;
        private readonly List<LineaCarrito> _carrito = new List<LineaCarrito>();   // pedido en curso
        private readonly DispatcherTimer _reloj = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        private bool _inicializando = true;

        public TiendaWindow(Empleado empleado, DateTime inicioSesion)
        {
            InitializeComponent();
            _empleado = empleado;

            // Datos del empleado y reloj en directo
            txtEmpleado.Text = "Dependiente: " + empleado.Nombre;

            // Mostrar gestión de trabajadores solo si es admin
            Visibility visibilidadAdmin = empleado.EsAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnRegistrarTrabajador.Visibility = visibilidadAdmin;
            btnEliminarTrabajador.Visibility = visibilidadAdmin;

            txtSesion.Text = "Sesión iniciada: " + inicioSesion.ToString("dd/MM/yyyy HH:mm:ss");
            ActualizarReloj();
            _reloj.Tick += (s, e) => ActualizarReloj();
            _reloj.Start();
            Closed += (s, e) => _reloj.Stop();

            // Desplegable de categorías: "Todas" + las de la base de datos
            List<Categoria> categorias = CategoriaDb.ObtenerTodas();
            categorias.Insert(0, new Categoria { Id = 0, Nombre = "Todas las categorías" });
            cmbCategoria.ItemsSource = categorias;
            cmbCategoria.SelectedIndex = 0;

            _inicializando = false;
            CargarArticulos();
            RefrescarCarrito();
        }

        private void ActualizarReloj()
        {
            txtReloj.Text = "Ahora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // ───────────── CATÁLOGO ─────────────

        // Cargar artículos filtrados por el texto buscado y la categoría seleccionada
        private void CargarArticulos()
        {
            int? categoriaId = cmbCategoria.SelectedValue is int id && id != 0 ? id : null;
            List<Articulo> articulos = ArticuloDb.Buscar(txtBuscar.Text.Trim(), categoriaId);
            lstArticulos.ItemsSource = articulos;
            txtEstado.Text = articulos.Count + " artículos mostrados · Mantequilla y Vainilla";
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_inicializando) return;
            CargarArticulos();
        }

        private void cmbCategoria_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_inicializando) return;
            CargarArticulos();
        }

        // Al elegir un artículo se muestra su detalle y se ajusta el máximo del slider al stock
        private void lstArticulos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstArticulos.SelectedItem is Articulo articulo)
            {
                txtDetalleNombre.Text = articulo.Nombre + " · " + articulo.Precio.ToString("N2") + " €";
                txtDetalleDescripcion.Text = articulo.Descripcion + " (" + articulo.StockTexto + ")";
                sliderCantidad.Minimum = 1;
                sliderCantidad.Maximum = Math.Max(1, articulo.Stock);
                sliderCantidad.Value = 1;
                sliderCantidad.IsEnabled = articulo.Stock > 0;
            }
            else
            {
                txtDetalleNombre.Text = "Elige un artículo de la cuadrícula";
                txtDetalleDescripcion.Text = "";
                sliderCantidad.Maximum = 1;
                sliderCantidad.Value = 1;
                sliderCantidad.IsEnabled = false;
            }
            ActualizarBotones();
        }

        // ───────────── PEDIDO ─────────────

        private void btnAnadir_Click(object sender, RoutedEventArgs e)
        {
            if (lstArticulos.SelectedItem is not Articulo articulo)
            {
                MessageBox.Show("Selecciona un artículo de la cuadrícula.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int cantidad = (int)sliderCantidad.Value;
            LineaCarrito linea = _carrito.FirstOrDefault(l => l.Articulo.Id == articulo.Id);
            int yaEnPedido = linea == null ? 0 : linea.Cantidad;

            // No se puede pedir más de lo que hay en stock
            if (yaEnPedido + cantidad > articulo.Stock)
            {
                MessageBox.Show("Solo quedan " + articulo.Stock + " unidades de " + articulo.Nombre + " (ya hay " + yaEnPedido + " en el pedido).",
                    "Stock insuficiente", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (linea == null)
                _carrito.Add(new LineaCarrito { Articulo = articulo, Cantidad = cantidad });
            else
                linea.Cantidad += cantidad;

            RefrescarCarrito();
        }

        private void btnQuitar_Click(object sender, RoutedEventArgs e)
        {
            if (lstCarrito.SelectedItem is LineaCarrito linea)
            {
                _carrito.Remove(linea);
                RefrescarCarrito();
            }
            else
            {
                MessageBox.Show("Selecciona una línea del pedido para quitarla.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Volver a dejar el pedido y el formulario como al principio
        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            _carrito.Clear();
            RefrescarCarrito();
            chkConfirmar.IsChecked = false;
            rbLocal.IsChecked = true;
            rbEfectivo.IsChecked = true;
            lstArticulos.SelectedItem = null;
            lstCarrito.SelectedItem = null;
        }

        private void lstCarrito_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ActualizarBotones();
        }

        // El botón Cobrar solo se activa si se confirma el pedido (como "Acepto las condiciones")
        private void chkConfirmar_Changed(object sender, RoutedEventArgs e)
        {
            ActualizarBotones();
        }

        // Al cambiar el tipo de servicio se recalcula el total
        private void Servicio_Checked(object sender, RoutedEventArgs e)
        {
            ActualizarTotal();
        }

        private void Bolsa_Checked(object sender, RoutedEventArgs e)
        {
            ActualizarTotal();
        }

        private void RefrescarCarrito()
        {
            lstCarrito.ItemsSource = null;
            lstCarrito.ItemsSource = new List<LineaCarrito>(_carrito);
            ActualizarTotal();
            ActualizarBotones();
        }

        private decimal ObtenerRecargo()
        {
            if (_carrito.Count == 0) return 0m;

            if (rbBolsa != null && rbBolsa.IsChecked == true)
                return 0.15m;

            return 0m;
        }

        private void ActualizarTotal()
        {
            if (txtTotal == null || txtDesglose == null) return;

            decimal subtotal = _carrito.Sum(l => l.Subtotal);
            decimal recargo = ObtenerRecargo();
            txtDesglose.Text = "Subtotal: " + subtotal.ToString("N2") + " € · Recargo: " + recargo.ToString("N2") + " €";
            txtTotal.Text = "TOTAL: " + (subtotal + recargo).ToString("N2") + " €";
        }

        private void ActualizarBotones()
        {
            if (btnAnadir == null || btnQuitar == null || btnCobrar == null) return;

            Articulo articulo = lstArticulos.SelectedItem as Articulo;
            btnAnadir.IsEnabled = articulo != null && articulo.Stock > 0;
            btnQuitar.IsEnabled = lstCarrito.SelectedItem != null;
            btnCobrar.IsEnabled = chkConfirmar.IsChecked == true && _carrito.Count > 0;
        }

        // ───────────── COBRO ─────────────

        private void btnCobrar_Click(object sender, RoutedEventArgs e)
        {
            if (_carrito.Count == 0)
            {
                MessageBox.Show("El pedido está vacío.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string servicio = "En tienda";
            string pago = rbTarjeta.IsChecked == true ? "Tarjeta" : "Efectivo";
            decimal recargo = rbBolsa.IsChecked == true ? 0.15m : 0m;
            decimal total = _carrito.Sum(l => l.Subtotal) + recargo;

            try
            {
                // Guarda la venta y descuenta el stock en una sola transacción
                int idVenta = VentaDb.Registrar(_empleado.Id, pago, servicio, recargo, _carrito);

                MessageBox.Show("Venta nº " + idVenta + " registrada.\n\nTotal: " + total.ToString("N2") + " €\nPago: " + pago +
                                "\nServicio: " + servicio + "\nAtendió: " + _empleado.Nombre,
                                "Venta realizada", MessageBoxButton.OK, MessageBoxImage.Information);

                _carrito.Clear();
                RefrescarCarrito();
                chkConfirmar.IsChecked = false;
                CargarArticulos();          // el stock ha cambiado
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock insuficiente", MessageBoxButton.OK, MessageBoxImage.Warning);
                CargarArticulos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar la venta: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ───────────── GESTIÓN DEL CATÁLOGO ─────────────

        private void btnNuevaCategoria_Click(object sender, RoutedEventArgs e)
        {
            AbrirVentanaCategoria(null);
        }
        private void btnNuevoArticulo_Click(object sender, RoutedEventArgs e)
        {
            AbrirVentanaArticulo(null);
        }

        private void btnEditarArticulo_Click(object sender, RoutedEventArgs e)
        {
            if (lstArticulos.SelectedItem is not Articulo seleccionado)
            {
                MessageBox.Show("Selecciona un artículo de la cuadrícula.", "Editar artículo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            AbrirVentanaArticulo(seleccionado);
        }

        // Abre la ventana emergente (articulo = null → artículo nuevo) y guarda el resultado
        private void AbrirVentanaCategoria(Categoria categoria)
        {
            if (HayPedidoEnCurso()) return;

            CategoriaWindow ventana = new CategoriaWindow(categoria) { Owner = this };
            if (ventana.ShowDialog() != true) return;

            try
            {
                if (ventana.Resultado.Id == 0)
                    CategoriaDb.Insertar(ventana.Resultado);
                else
                    CategoriaDb.Actualizar(ventana.Resultado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar la categoría: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CargarCategorias();
        }

        private void CargarCategorias()
        {
            int? categoriaSeleccionadaId = cmbCategoria.SelectedValue is int id ? id : null;

            List<Categoria> categorias = CategoriaDb.ObtenerTodas();
            categorias.Insert(0, new Categoria { Id = 0, Nombre = "Todas las categorías" });

            cmbCategoria.ItemsSource = categorias;
            cmbCategoria.SelectedValue = categoriaSeleccionadaId ?? 0;
        }

        private void AbrirVentanaArticulo(Articulo articulo)
        {
            if (HayPedidoEnCurso()) return;

            ArticuloWindow ventana = new ArticuloWindow(CategoriaDb.ObtenerTodas(), articulo) { Owner = this };
            if (ventana.ShowDialog() != true) return;

            try
            {
                if (ventana.Resultado.Id == 0)
                    ArticuloDb.Insertar(ventana.Resultado);
                else
                    ArticuloDb.Actualizar(ventana.Resultado);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el artículo: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CargarArticulos();
        }

        private void btnEliminarArticulo_Click(object sender, RoutedEventArgs e)
        {
            if (lstArticulos.SelectedItem is not Articulo seleccionado)
            {
                MessageBox.Show("Selecciona un artículo de la cuadrícula.", "Eliminar artículo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (HayPedidoEnCurso()) return;

            MessageBoxResult respuesta = MessageBox.Show("¿Eliminar el artículo \"" + seleccionado.Nombre + "\"?",
                "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            try
            {
                ArticuloDb.Eliminar(seleccionado.Id);
            }
            catch (SQLiteException ex) when (Db.EsRestriccion(ex))
            {
                // Los artículos que ya se han vendido no se pueden borrar (clave ajena en LineasVenta)
                MessageBox.Show("No se puede eliminar un artículo que ya se ha vendido.\nPuedes ponerle stock 0 desde Editar.",
                    "Artículo con ventas", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar el artículo: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CargarArticulos();
        }

        // Para no descuadrar el pedido, no se toca el catálogo mientras haya un pedido sin cobrar
        private bool HayPedidoEnCurso()
        {
            if (_carrito.Count == 0) return false;

            MessageBox.Show("Cobra o limpia el pedido actual antes de modificar el catálogo.", "Pedido en curso",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return true;
        }

        // ───────────── SESIÓN ─────────────

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            if (_carrito.Count > 0)
            {
                MessageBoxResult respuesta = MessageBox.Show("Hay un pedido sin cobrar. ¿Cerrar sesión igualmente?",
                    "Cerrar sesión", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (respuesta != MessageBoxResult.Yes) return;
            }

            new LoginWindow().Show();
            Close();
        }

        private void btnRegistrarTrabajador_Click(object sender, RoutedEventArgs e)
        {
            if (_empleado == null || !_empleado.EsAdmin)
            {
                MessageBox.Show("Solo un administrador puede registrar nuevos trabajadores.",
                                "Acceso denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            new RegistroWindow { Owner = this, EsSolicitanteAdmin = _empleado.EsAdmin }.ShowDialog();
        }

        private void btnEliminarTrabajador_Click(object sender, RoutedEventArgs e)
        {
            if (_empleado == null || !_empleado.EsAdmin)
            {
                MessageBox.Show("Solo un administrador puede eliminar trabajadores.",
                                "Acceso denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Cargar solo los trabajadores activos que NO sean admin
            var trabajadores = EmpleadoDb.ObtenerActivos().Where(emp => !emp.EsAdmin).ToList();

            if (trabajadores.Count == 0)
            {
                MessageBox.Show("No hay trabajadores activos para eliminar.", "Aviso",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Window ventanaSeleccion = new Window
            {
                Title = "Eliminar trabajador",
                Width = 360,
                Height = 190,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.NoResize,
                FontFamily = this.FontFamily,
                Background = this.Background,
                Foreground = this.Foreground
            };

            StackPanel panel = new StackPanel { Margin = new Thickness(16) };
            panel.Children.Add(new TextBlock
            {
                Text = "Selecciona el trabajador que deseas eliminar:",
                Margin = new Thickness(0, 0, 0, 8),
                FontWeight = FontWeights.Bold
            });

            ComboBox cmb = new ComboBox
            {
                ItemsSource = trabajadores,
                DisplayMemberPath = "Nombre",
                SelectedIndex = 0,
                Margin = new Thickness(0, 0, 0, 14),
                Padding = new Thickness(6)
            };
            panel.Children.Add(cmb);

            Button btnConfirmar = new Button
            {
                Content = "Confirmar eliminación",
                Style = (Style)FindResource("BotonPeligro"),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            btnConfirmar.Click += (s, args) =>
            {
                if (cmb.SelectedItem is Empleado seleccionado)
                {
                    var resp = MessageBox.Show(
                        $"¿Seguro que deseas dar de baja a {seleccionado.Nombre} ({seleccionado.Usuario})?",
                        "Confirmar baja", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (resp == MessageBoxResult.Yes)
                    {
                        if (EmpleadoDb.EliminarTrabajador(seleccionado.Id, _empleado.EsAdmin))
                        {
                            MessageBox.Show("Trabajador eliminado correctamente.", "Listo",
                                            MessageBoxButton.OK, MessageBoxImage.Information);
                            ventanaSeleccion.Close();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar al trabajador.", "Error",
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            };

            panel.Children.Add(btnConfirmar);
            ventanaSeleccion.Content = panel;
            ventanaSeleccion.ShowDialog();
        }
    }
}