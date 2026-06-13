using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FerreteriaSV
{
    /// <summary>
    /// Lógica de interacción para RegistroClienteWindow.xaml
    /// </summary>
    public partial class RegistroClienteWindow : Window
    {
        private Dictionary<string, List<string>> municipios =
        new Dictionary<string, List<string>>();
        public RegistroClienteWindow()
        {
            InitializeComponent();
            CargarDepartamentos();
            CargarMunicipios();
            
        }

        private void CargarDepartamentos()
        {
            cmbDepartamento.Items.Add("Ahuachapán");
            cmbDepartamento.Items.Add("Cabañas");
            cmbDepartamento.Items.Add("Chalatenango");
            cmbDepartamento.Items.Add("Cuscatlán");
            cmbDepartamento.Items.Add("La Libertad");
            cmbDepartamento.Items.Add("La Paz");
            cmbDepartamento.Items.Add("La Unión");
            cmbDepartamento.Items.Add("Morazán");
            cmbDepartamento.Items.Add("San Miguel");
            cmbDepartamento.Items.Add("San Salvador");
            cmbDepartamento.Items.Add("San Vicente");
            cmbDepartamento.Items.Add("Santa Ana");
            cmbDepartamento.Items.Add("Sonsonate");
            cmbDepartamento.Items.Add("Usulután");
        }

        private void CargarMunicipios()
        {
            municipios["La Libertad"] = new List<string>()
    {
        "Colón",
        "Santa Tecla",
        "Antiguo Cuscatlán",
        "Quezaltepeque",
        "San Juan Opico"
    };

            municipios["San Salvador"] = new List<string>()
    {
        "San Salvador",
        "Soyapango",
        "Mejicanos",
        "Apopa",
        "Ilopango"
    };

            municipios["Sonsonate"] = new List<string>()
    {
        "Sonsonate",
        "Acajutla",
        "Izalco",
        "Nahuizalco",
        "Armenia"
    };
        }

        private void rbNatural_Checked(object sender, RoutedEventArgs e)
        {
            if (lblNombre == null)
                return;

            lblNombre.Text = "Nombres *";

            panelApellidos.Visibility = Visibility.Visible;

            lblDocumento.Text = "DUI *";

            lblFormato.Text = "Formato: 00000000-0";

            txtDocumento.Clear();
        }

        private void rbJuridica_Checked(object sender, RoutedEventArgs e)
        {
            if (lblNombre == null)
                return;

            lblNombre.Text = "Razón Social *";

            panelApellidos.Visibility = Visibility.Collapsed;

            lblDocumento.Text = "NIT *";

            lblFormato.Text = "Formato: 0000-000000-000-0";

            txtDocumento.Clear();

        }

        private bool modificandoDocumento = false;
        private void txtDocumento_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (modificandoDocumento)
                return;

            modificandoDocumento = true;

            string numeros = new string(
                txtDocumento.Text.Where(char.IsDigit).ToArray());

            if (rbNatural.IsChecked == true)
            {
                if (numeros.Length > 9)
                    numeros = numeros.Substring(0, 9);

                if (numeros.Length > 8)
                    txtDocumento.Text =
                        numeros.Insert(8, "-");
                else
                    txtDocumento.Text = numeros;
            }
            else
            {
                if (numeros.Length > 14)
                    numeros = numeros.Substring(0, 14);

                if (numeros.Length > 4)
                    numeros = numeros.Insert(4, "-");

                if (numeros.Length > 11)
                    numeros = numeros.Insert(11, "-");

                if (numeros.Length > 15)
                    numeros = numeros.Insert(15, "-");

                txtDocumento.Text = numeros;
            }

            txtDocumento.SelectionStart =
                txtDocumento.Text.Length;

            modificandoDocumento = false;
        }

        private bool ValidarDUI(string dui)
        {
            dui = dui.Replace("-", "");

            if (dui.Length != 9)
                return false;

            int suma = 0;

            for (int i = 0; i < 8; i++)
            {
                suma += (dui[i] - '0') * (9 - i);
            }

            int verificador = 10 - (suma % 10);

            if (verificador == 10)
                verificador = 0;

            return verificador == (dui[8] - '0');
        }

        private bool modificandoTelefono = false;

        private void txtTelefono_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (modificandoTelefono) return;

            modificandoTelefono = true;

            string numeros = new string(
                txtTelefono.Text.Where(char.IsDigit).ToArray());

            if (numeros.Length > 8)
                numeros = numeros.Substring(0, 8);

            if (numeros.Length > 4)
                txtTelefono.Text =
                    numeros.Insert(4, "-");
            else
                txtTelefono.Text = numeros;

            txtTelefono.SelectionStart =
                txtTelefono.Text.Length;

            modificandoTelefono = false;
        }

        private void cmbDepartamento_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cmbMunicipio.Items.Clear();

            if (cmbDepartamento.SelectedItem == null)
                return;

            string departamento =
                cmbDepartamento.SelectedItem.ToString();

            if (municipios.ContainsKey(departamento))
            {
                foreach (string municipio in municipios[departamento])
                {
                    cmbMunicipio.Items.Add(municipio);
                }
            }
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            rbNatural.IsChecked = true;

            txtNombre.Clear();
            txtApellidos.Clear();
            txtDocumento.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();

            cmbDepartamento.SelectedIndex = -1;
            cmbMunicipio.Items.Clear();

            chkPreferencial.IsChecked = false;

            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            List<string> errores = new List<string>();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                errores.Add("Nombre o Razón Social es obligatorio.");

            if (rbNatural.IsChecked == true &&
                string.IsNullOrWhiteSpace(txtApellidos.Text))
                errores.Add("Apellidos son obligatorios.");

            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                errores.Add("Documento obligatorio.");
            }
            else
            {
                if (rbNatural.IsChecked == true)
                {
                    if (!ValidarDUI(txtDocumento.Text))
                        errores.Add("DUI inválido.");
                }
                else
                {
                    if (!ValidarNIT(txtDocumento.Text))
                        errores.Add("NIT inválido.");
                }
            }

            if (!Regex.IsMatch(
                txtTelefono.Text,
                @"^\d{4}-\d{4}$"))
            {
                errores.Add("Teléfono inválido.");
            }

            if (!string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                if (!EmailValido(txtCorreo.Text))
                    errores.Add("Correo inválido.");
            }

            if (cmbDepartamento.SelectedItem == null)
                errores.Add("Seleccione un departamento.");

            if (cmbMunicipio.SelectedItem == null)
                errores.Add("Seleccione un municipio.");

            if (txtDireccion.Text.Length < 10)
                errores.Add("La dirección debe tener mínimo 10 caracteres.");

            if (txtDireccion.Text.Length > 250)
                errores.Add("La dirección no puede superar 250 caracteres.");

            if (errores.Count > 0)
            {
                MessageBox.Show(
                    string.Join("\n", errores),
                    "Errores encontrados",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBox.Show(
                "Cliente registrado correctamente",
                "Éxito",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            btnLimpiar_Click(null, null);
        }

        private bool EmailValido(string email)
        {
            return Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private bool ValidarNIT(string nit)
        {
            return Regex.IsMatch(
                nit,
                @"^\d{4}-\d{6}-\d{3}-\d{1}$");
        }
    }
}
