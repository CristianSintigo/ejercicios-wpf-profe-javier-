using System;
using System.Collections.Generic;
using System.Text;

namespace FerreteriaSV
{
    internal class InventarioProducto
    {
        public string Codigo { get; set; }

        public string Nombre { get; set; }

        public string Categoria { get; set; }

        public int Stock { get; set; }

        public int StockMinimo { get; set; }

        public decimal Precio { get; set; }

        public string Estado
        {
            get
            {
                if (Stock == 0)
                    return "Agotado";

                if (Stock < StockMinimo)
                    return "Bajo";

                return "Normal";
            }
        }
    }
}
