using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PlanillaSV
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SoloNumeros(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.]");
            e.Handled = regex.IsMatch(e.Text);
        }

        private decimal CalcularRenta(decimal baseRenta)
        {
            if (baseRenta <= 472.00m)
            {
                return 0;
            }
            else if (baseRenta <= 895.24m)
            {
                return ((baseRenta - 472.00m) * 0.10m) + 17.67m;
            }
            else if (baseRenta <= 2038.10m)
            {
                return ((baseRenta - 895.24m) * 0.20m) + 60.00m;
            }
            else
            {
                return ((baseRenta - 2038.10m) * 0.30m) + 288.57m;
            }
        }

        private void btnCalcular_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre.");
                return;
            }

            if (txtNombre.Text.Length < 5)
            {
                MessageBox.Show("El nombre debe tener al menos 5 caracteres.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSalario.Text))
            {
                MessageBox.Show("Ingrese el salario.");
                return;
            }

            decimal salarioBase;

            if (!decimal.TryParse(txtSalario.Text, out salarioBase))
            {
                MessageBox.Show("Salario inválido.");
                return;
            }

            if (salarioBase < 365)
            {
                MessageBox.Show("El salario mínimo es $365.00");
                return;
            }

            decimal bonificacion = 0;
            decimal comision = 0;

            decimal.TryParse(txtBonificacion.Text, out bonificacion);
            decimal.TryParse(txtComision.Text, out comision);

            decimal devengado = salarioBase + bonificacion + comision;

            // ISSS
            decimal baseISSS = Math.Min(devengado, 1000m);
            decimal isss = baseISSS * 0.03m;

            // AFP
            decimal afp = devengado * 0.0725m;

            // Base para renta
            decimal baseRenta = devengado - isss - afp;

            decimal renta = CalcularRenta(baseRenta);

            decimal totalDescuentos = isss + afp + renta;

            decimal liquido = devengado - totalDescuentos;

            var lista = new List<ConceptoPlanilla>()
    {
        new ConceptoPlanilla
        {
            Concepto="Salario base + bonificación + comisiones",
            Monto=devengado
        },
        new ConceptoPlanilla
        {
            Concepto="ISSS empleado",
            Monto=-isss
        },
        new ConceptoPlanilla
        {
            Concepto="AFP empleado",
            Monto=-afp
        },
        new ConceptoPlanilla
        {
            Concepto="Renta",
            Monto=-renta
        },
        new ConceptoPlanilla
        {
            Concepto="Total descuentos",
            Monto=-totalDescuentos
        }
    };

            dgPlanilla.ItemsSource = lista;

            lblLiquido.Text = "$ " + liquido.ToString("N2");

            btnImprimir.IsEnabled = true;
        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            txtNombre.Clear();
            txtCargo.Clear();
            txtSalario.Clear();

            txtBonificacion.Text = "0.00";
            txtComision.Text = "0.00";

            dgPlanilla.ItemsSource = null;

            lblLiquido.Text = "$ 0.00";

            btnImprimir.IsEnabled = false;
        }

        private void btnImprimir_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Boleta enviada a impresora (simulado)");
        }
    }
}