using System;
using System.Collections.Generic;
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
    /// Lógica de interacción para InventarioWindow.xaml
    /// </summary>
    public partial class InventarioWindow : Window
    {
        private List<InventarioProducto> productos =
           new List<InventarioProducto>();
        public InventarioWindow()
        {
            InitializeComponent();

            CargarDatos();
            CargarCombos();
            AplicarFiltros();
        }

        private void CargarDatos()
        {
            productos = new List<InventarioProducto>()
    {
        new InventarioProducto{Codigo="P0142",Nombre="Cemento gris CESSA",Categoria="Construcción",Stock=38,StockMinimo=20,Precio=9.50m},
        new InventarioProducto{Codigo="P0143",Nombre="Cemento blanco HOLCIM",Categoria="Construcción",Stock=8,StockMinimo=15,Precio=11.50m},
        new InventarioProducto{Codigo="P0144",Nombre="Cemento albañilería",Categoria="Construcción",Stock=0,StockMinimo=10,Precio=8.50m},
        new InventarioProducto{Codigo="P0145",Nombre="Cemento MAYA",Categoria="Construcción",Stock=52,StockMinimo=25,Precio=10.00m},

        new InventarioProducto{Codigo="P0201",Nombre="Pintura Blanca",Categoria="Pinturas",Stock=15,StockMinimo=10,Precio=18.50m},
        new InventarioProducto{Codigo="P0202",Nombre="Pintura Azul",Categoria="Pinturas",Stock=3,StockMinimo=8,Precio=18.50m},

        new InventarioProducto{Codigo="P0301",Nombre="Tubo PVC",Categoria="Plomería",Stock=0,StockMinimo=5,Precio=6.75m},
        new InventarioProducto{Codigo="P0302",Nombre="Codo PVC",Categoria="Plomería",Stock=40,StockMinimo=10,Precio=0.75m},

        new InventarioProducto{Codigo="P0401",Nombre="Cable THHN",Categoria="Electricidad",Stock=100,StockMinimo=20,Precio=1.25m},
        new InventarioProducto{Codigo="P0402",Nombre="Tomacorriente",Categoria="Electricidad",Stock=5,StockMinimo=15,Precio=3.50m}
    };
        }

        private void CargarCombos()
        {
            cmbCategoria.Items.Add("Todas");

            foreach (var categoria in
                productos.Select(x => x.Categoria)
                         .Distinct()
                         .OrderBy(x => x))
            {
                cmbCategoria.Items.Add(categoria);
            }

            cmbCategoria.SelectedIndex = 0;

            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("Normal");
            cmbEstado.Items.Add("Bajo");
            cmbEstado.Items.Add("Agotado");

            cmbEstado.SelectedIndex = 0;
        }

        private void AplicarFiltros()
        {
            var consulta = productos.AsEnumerable();

            string texto =
                txtBuscar.Text.ToLower();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                consulta = consulta.Where(x =>
                    x.Nombre.ToLower().Contains(texto)
                    ||
                    x.Codigo.ToLower().Contains(texto));
            }

            if (cmbCategoria.SelectedIndex > 0)
            {
                consulta = consulta.Where(x =>
                    x.Categoria ==
                    cmbCategoria.SelectedItem.ToString());
            }

            if (cmbEstado.SelectedIndex > 0)
            {
                consulta = consulta.Where(x =>
                    x.Estado ==
                    cmbEstado.SelectedItem.ToString());
            }

            var lista = consulta.ToList();

            dgInventario.ItemsSource = lista;

            ActualizarKPIs(lista);
        }

        private void ActualizarKPIs(
    List<InventarioProducto> lista)
        {
            lblTotalProductos.Text =
                lista.Count.ToString();

            lblAlerta.Text =
                lista.Count(x => x.Estado == "Bajo")
                .ToString();

            lblAgotados.Text =
                lista.Count(x => x.Estado == "Agotado")
                .ToString();

            decimal valor =
                lista.Sum(x => x.Stock * x.Precio);

            lblValorTotal.Text =
                valor.ToString("C");

            lblResultados.Text =
                $"Mostrando {lista.Count} de {productos.Count} resultados";

            if (lista.Count == 0)
            {
                MessageBox.Show(
                    "Sin productos con esos filtros");
            }
        }

        private void txtBuscar_TextChanged(
    object sender,
    System.Windows.Controls.TextChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void Filtro_Changed(
            object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void BtnExcel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
        "Exportación a Excel simulada.");
        }

        private void BtnPDF_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
       "Exportación a PDF simulada.");
        }
    }
}
