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
    /// Lógica de interacción para MenuPrincipalWindow.xaml
    /// </summary>
    public partial class MenuPrincipalWindow : Window
    {
        public MenuPrincipalWindow()
        {
            InitializeComponent();
        }

        private void btnEj1_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow ventana = new LoginWindow();
            ventana.ShowDialog();
        }

        private void btnEj2_Click(object sender, RoutedEventArgs e)
        {

            RegistroClienteWindow ventana =
                new RegistroClienteWindow();

            ventana.ShowDialog();
        }

        private void btnEj3_Click(object sender, RoutedEventArgs e)
        {
            PuntoVentaWindow ventana =
               new PuntoVentaWindow();

            ventana.ShowDialog();
        }

        private void btnEj4_Click(object sender, RoutedEventArgs e)
        {
            InventarioWindow ventana =
               new InventarioWindow();

            ventana.ShowDialog();
        }
    }
}
