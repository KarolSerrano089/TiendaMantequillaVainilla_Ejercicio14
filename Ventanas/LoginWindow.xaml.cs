using System.Windows;
using System.Windows.Threading;
using TiendaMantequillaVainilla.Database;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Ventanas
{
    public partial class LoginWindow : Window
    {
        // Temporizador que actualiza la fecha y hora cada segundo
        private readonly DispatcherTimer _reloj = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

        public LoginWindow()
        {
            InitializeComponent();

            try
            {
                // Crea la base de datos y los datos de ejemplo si hace falta
                Db.Inicializar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la base de datos: " + ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
                return;
            }

            ActualizarReloj();
            _reloj.Tick += (s, e) => ActualizarReloj();
            _reloj.Start();

            txtUsuario.Focus();
        }

        private void ActualizarReloj()
        {
            txtFechaHora.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void btnEntrar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();

            if (usuario.Length == 0 || txtPass.Password.Length == 0)
            {
                MostrarError("Escribe el usuario y la contraseña.");
                return;
            }

            // Comprobar usuario y contraseña en la base de datos
            Empleado empleado = EmpleadoDb.Validar(usuario, txtPass.Password);
            if (empleado == null)
            {
                MostrarError("Usuario o contraseña incorrectos.");
                txtPass.Clear();
                txtPass.Focus();
                return;
            }

            // Guardar la fecha y hora del inicio de sesión y abrir la tienda
            DateTime inicio = DateTime.Now;
            EmpleadoDb.RegistrarAcceso(empleado.Id, inicio);

            _reloj.Stop();
            TiendaWindow tienda = new TiendaWindow(empleado, inicio);
            tienda.Show();
            Close();
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MostrarError(string mensaje)
        {
            txtError.Text = mensaje;
            txtError.Visibility = Visibility.Visible;
        }
    }
}
