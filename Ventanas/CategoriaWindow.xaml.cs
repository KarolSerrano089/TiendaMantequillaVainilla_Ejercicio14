using System.Windows;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Ventanas
{
    public partial class CategoriaWindow : Window
    {
        private readonly Categoria _categoriaOriginal;

        public Categoria Resultado { get; private set; }

        public CategoriaWindow(Categoria categoria = null)
        {
            InitializeComponent();
            _categoriaOriginal = categoria;

            if (categoria != null)
            {
                lblTitulo.Text = "EDITAR CATEGORÍA";
                txtNombre.Text = categoria.Nombre;
            }
            else
            {
                lblTitulo.Text = "NUEVA CATEGORÍA";
            }

            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                txtError.Text = "El nombre de la categoría es obligatorio.";
                txtError.Visibility = Visibility.Visible;
                txtNombre.Focus();
                return;
            }

            Resultado = new Categoria
            {
                Id = _categoriaOriginal?.Id ?? 0,
                Nombre = nombre
            };

            DialogResult = true;
        }
    }
}