using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace FerreteriaSV
{
    internal class LineaVenta
    {
        private int cantidad;

        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public int Cantidad
        {
            get => cantidad;
            set
            {
                cantidad = value;
                OnPropertyChanged(nameof(Cantidad));
                OnPropertyChanged(nameof(Subtotal));
            }
        }

        public decimal Subtotal =>
            Cantidad * Precio;

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propiedad));
        }
    }
}

