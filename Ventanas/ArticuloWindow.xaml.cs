using System.Globalization;
using System.Windows;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Ventanas
{
    public partial class ArticuloWindow : Window
    {
        // Artículo resultante (copia): la ventana principal lo guarda en la BD si se acepta
        public Articulo Resultado { get; private set; }

        // articulo = null → artículo nuevo; articulo != null → editar ese artículo
        public ArticuloWindow(List<Categoria> categorias, Articulo articulo = null)
        {
            InitializeComponent();
            cmbCategoria.ItemsSource = categorias;

            List<string> iconos = new List<string> { "🍰", "🎂", "🥕", "🍪", "🥐", "🍩", "🧁", "🍫", "☕", "🍊", "🍞" };

            if (articulo == null)
            {
                Resultado = new Articulo();
                lblTitulo.Text = "NUEVO ARTÍCULO";
                Title = "Nuevo artículo";
                sliderStock.Value = 10;
                cmbCategoria.SelectedIndex = categorias.Count > 0 ? 0 : -1;
                cmbIcono.ItemsSource = iconos;
                cmbIcono.SelectedIndex = 0;
            }
            else
            {
                // Se trabaja con una copia para no modificar la cuadrícula si se pulsa Cancelar
                Resultado = new Articulo
                {
                    Id = articulo.Id,
                    Nombre = articulo.Nombre,
                    Descripcion = articulo.Descripcion,
                    Precio = articulo.Precio,
                    Stock = articulo.Stock,
                    CategoriaId = articulo.CategoriaId,
                    CategoriaNombre = articulo.CategoriaNombre
                };

                lblTitulo.Text = "EDITAR ARTÍCULO";
                Title = "Editar artículo";
                txtNombre.Text = articulo.Nombre;
                txtDescripcion.Text = articulo.Descripcion;
                txtPrecio.Text = articulo.Precio.ToString("0.00");
                sliderStock.Maximum = Math.Max(100, articulo.Stock);
                sliderStock.Value = articulo.Stock;
                cmbCategoria.SelectedValue = articulo.CategoriaId;

            }

            txtNombre.Focus();
        }

        // Validar los campos y cerrar la ventana con resultado "aceptado"
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarError("El nombre es obligatorio.");
                return;
            }

            // Se aceptan tanto "2,50" como "2.50"
            string textoPrecio = txtPrecio.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoPrecio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal precio) || precio < 0)
            {
                MostrarError("El precio debe ser un número mayor o igual que 0.");
                return;
            }

            if (cmbCategoria.SelectedValue is not int categoriaId)
            {
                MostrarError("Selecciona una categoría.");
                return;
            }

            if (cmbIcono.SelectedItem is not string icono)
            {
                MostrarError("Selecciona un icono.");
                return;
            }

            Resultado.Nombre = txtNombre.Text.Trim();
            Resultado.Descripcion = txtDescripcion.Text.Trim();
            Resultado.Precio = precio;
            Resultado.Stock = (int)sliderStock.Value;
            Resultado.CategoriaId = categoriaId;

            DialogResult = true;
        }

        private void MostrarError(string mensaje)
        {
            txtError.Text = mensaje;
            txtError.Visibility = Visibility.Visible;
        }
    }
}
