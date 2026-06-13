using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FerreteriaSV
{
    public static class Configuracion
    {
        private static string ruta = "correo.txt";

        public static void GuardarCorreo(string correo)
        {
            File.WriteAllText(ruta, correo);
        }

        public static string ObtenerCorreo()
        {
            if (File.Exists(ruta))
                return File.ReadAllText(ruta);

            return "";
        }

        public static void BorrarCorreo()
        {
            if (File.Exists(ruta))
                File.Delete(ruta);
        }
    }
}
