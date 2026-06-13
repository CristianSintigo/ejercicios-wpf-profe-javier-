using System;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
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
    /// Lógica de interacción para PuntoVentaWindow.xaml
    /// </summary>
    public partial class PuntoVentaWindow : Window
    {
        ObservableCollection<LineaVenta> detalle =
           new ObservableCollection<LineaVenta>();

        List<Producto> productos =
    new List<Producto>()
{
    new Producto()
    {
        Codigo="P0142",
        Nombre="Cemento gris CESSA",
        Precio=9.50m
    },

    new Producto()
    {
        Codigo="P0078",
        Nombre="Varilla #4 corrugada",
        Precio=7.20m
    },

    new Producto()
    {
        Codigo="P0331",
        Nombre="Block 15x20x40",
        Precio=0.45m
    },

    new Producto()
    {
        Codigo="P0205",
        Nombre="Arena de río (m³)",
        Precio=32.00m
    },

    new Producto()
    {
        Codigo="P0157",
        Nombre="Clavo 2.5 libra",
        Precio=1.10m
    },

    new Producto()
    {
        Codigo="P0101",
        Nombre="Pintura blanca galón",
        Precio=18.50m
    },

    new Producto()
    {
        Codigo="P0102",
        Nombre="Brocha profesional",
        Precio=4.25m
    },

    new Producto()
    {
        Codigo="P0103",
        Nombre="Tubo PVC 1/2",
        Precio=6.75m
    }
};
        public PuntoVentaWindow()
        {
            InitializeComponent();

            dgDetalle.ItemsSource = detalle;
            dgDetalle.ItemsSource = detalle;

            dgDetalle.CellEditEnding += DgDetalle_CellEditEnding;
        }

        private void DgDetalle_CellEditEnding(
    object sender,
    DataGridCellEditEndingEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ActualizarTotales();
            }));
        }
        private void ActualizarTotales()
        {
            decimal subtotal =
                detalle.Sum(x => x.Subtotal);

            decimal iva =
                subtotal * 0.13m;

            decimal total =
                subtotal + iva;

            lblSubtotal.Text =
                $"Subtotal: {subtotal:C}";

            lblIVA.Text =
                $"IVA: {iva:C}";

            lblTotal.Text =
                $"Total: {total:C}";
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            string codigo =
        txtBuscar.Text.Trim();

            Producto producto =
                productos.FirstOrDefault(
                    p => p.Codigo.ToUpper()
                    == codigo.ToUpper());

            if (producto == null)
            {
                MessageBox.Show(
                    "Producto no encontrado");

                return;
            }

            if (!int.TryParse(
                txtCantidad.Text,
                out int cantidad))
            {
                MessageBox.Show(
                    "Cantidad inválida");

                return;
            }

            if (cantidad <= 0)
            {
                MessageBox.Show(
                    "La cantidad debe ser mayor que cero");

                return;
            }

            LineaVenta existente =
                detalle.FirstOrDefault(
                    x => x.Codigo == producto.Codigo);

            if (existente != null)
            {
                existente.Cantidad += cantidad;

                dgDetalle.Items.Refresh();
            }
            else
            {
                detalle.Add(
                    new LineaVenta()
                    {
                        Codigo = producto.Codigo,
                        Nombre = producto.Nombre,
                        Precio = producto.Precio,
                        Cantidad = cantidad
                    });
            }

            ActualizarTotales();

            txtBuscar.Clear();

            txtCantidad.Text = "1";
        }

        private void Eliminar_Click(
    object sender,
    RoutedEventArgs e)
        {
            Button boton =
                sender as Button;

            LineaVenta linea =
                boton.DataContext as LineaVenta;

            if (linea != null)
            {
                detalle.Remove(linea);

                ActualizarTotales();
            }
        }

        private void btnAnular_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult respuesta =
        MessageBox.Show(
            "¿Desea anular la venta?",
            "Confirmar",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

            if (respuesta == MessageBoxResult.Yes)
            {
                detalle.Clear();

                ActualizarTotales();

                txtBuscar.Clear();

                txtCantidad.Text = "1";
            }
        }

        private void btnPendiente_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
             "Venta guardada como pendiente.",
              "Información",
              MessageBoxButton.OK,
              MessageBoxImage.Information);
        }

        private void btnCobrar_Click(object sender, RoutedEventArgs e)
        {
            if (detalle.Count == 0)
            {
                MessageBox.Show(
                    "Debe agregar al menos un producto.");

                return;
            }

            MessageBox.Show(
                "Venta cobrada correctamente.\nFactura enviada a impresora (simulado).",
                "Éxito",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            detalle.Clear();

            ActualizarTotales();

            txtBuscar.Clear();

            txtCantidad.Text = "1";
        }

        private void txtBuscar_KeyDown(
    object sender,
    KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                btnAgregar_Click(null, null);
            }
        }
    }
}
