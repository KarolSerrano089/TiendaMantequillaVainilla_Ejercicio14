using System.Data.SQLite;
using System.Windows;
using TiendaMantequillaVainilla.Database;

namespace TiendaMantequillaVainilla.Ventanas
{
    public partial class RegistroWindow : Window
    {
        public bool EsSolicitanteAdmin { get; set; }

        public RegistroWindow()
        {
            InitializeComponent();
            txtNombre.Focus();
        }

        // Validar los datos y guardar el nuevo trabajador en la base de datos
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string usuario = txtUsuario.Text.Trim().ToLowerInvariant();   // el usuario se guarda en minúsculas

            if (nombre.Length == 0)
            {
                MostrarError("El nombre es obligatorio.");
                return;
            }

            if (usuario.Length == 0)
            {
                MostrarError("El usuario es obligatorio.");
                return;
            }

            if (txtPass.Password.Length < 4)
            {
                MostrarError("La contraseña debe tener al menos 4 caracteres.");
                return;
            }

            if (txtPass.Password != txtPass2.Password)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                EmpleadoDb.Insertar(usuario, txtPass.Password, nombre, EsSolicitanteAdmin);
            }
            catch (UnauthorizedAccessException ex)
            {
                MostrarError(ex.Message);
                return;
            }
            catch (SQLiteException ex) when (Db.EsRestriccion(ex))
            {
                // El campo Usuario es UNIQUE: no puede haber dos trabajadores con el mismo usuario
                MostrarError("Ya existe un trabajador con ese usuario.");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar al trabajador: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MessageBox.Show("Trabajador \"" + nombre + "\" registrado.\nYa puede iniciar sesión con el usuario \"" + usuario + "\".",
                "Registro correcto", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
        }

        private void MostrarError(string mensaje)
        {
            txtError.Text = mensaje;
            txtError.Visibility = Visibility.Visible;
        }
    }
}