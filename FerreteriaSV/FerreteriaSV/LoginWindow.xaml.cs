using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace FerreteriaSV
{
    public partial class LoginWindow : Window
    {
        List<Usuario> usuarios = new List<Usuario>()
        {
            new Usuario()
            {
                Nombre = "Maria Hernandez",
                Correo = "maria.hernandez@ferreteria.sv",
                Password = "123456"
            },

            new Usuario()
            {
                Nombre = "Carlos Perez",
                Correo = "carlos@ferreteria.sv",
                Password = "654321"
            }
        };

        public LoginWindow()
        {
            InitializeComponent();

            txtCorreo.Focus();

            string correoGuardado =
     Configuracion.ObtenerCorreo();

            if (!string.IsNullOrEmpty(correoGuardado))
            {
                txtCorreo.Text = correoGuardado;
                chkRecordarme.IsChecked = true;
            }
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            LimpiarErrores();

            if (!Validar())
                return;

            btnLogin.IsEnabled = false;

            await Task.Delay(800);

            string correo = txtCorreo.Text.Trim();
            string password = txtPassword.Password;

            var usuario = usuarios.FirstOrDefault(u =>
                u.Correo == correo &&
                u.Password == password);

            btnLogin.IsEnabled = true;

            if (usuario == null)
            {
                MessageBox.Show(
                    "Correo o contraseña incorrectos",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            if (chkRecordarme.IsChecked == true)
            {
                Configuracion.GuardarCorreo(correo);
            }
            else
            {
                Configuracion.BorrarCorreo();
            }

            MainWindow ventana =
                new MainWindow(usuario.Nombre);

            ventana.Show();

            this.Close();
        }

        private bool Validar()
        {
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(correo))
            {
                lblCorreoError.Text = "El correo es obligatorio";
                txtCorreo.BorderBrush = Brushes.Red;
                txtCorreo.Focus();
                return false;
            }

            if (!Regex.IsMatch(
                correo,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblCorreoError.Text = "Correo no válido";
                txtCorreo.BorderBrush = Brushes.Red;
                txtCorreo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password)
                || txtPassword.Password.Length < 6)
            {
                lblPasswordError.Text =
                    "La contraseña debe tener al menos 6 caracteres";

                txtPassword.BorderBrush = Brushes.Red;
                txtPassword.Focus();

                return false;
            }

            return true;
        }

        private void LimpiarErrores()
        {
            lblCorreoError.Text = "";
            lblPasswordError.Text = "";

            txtCorreo.ClearValue(BorderBrushProperty);
            txtPassword.ClearValue(BorderBrushProperty);
        }

        private void Hyperlink_Click(object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Contacta al administrador");
        }
    }
}