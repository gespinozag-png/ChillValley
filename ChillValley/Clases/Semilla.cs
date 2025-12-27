using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley.Clases
{
    namespace Semillas
    {
        internal interface ISemilla
        {

            void MostrarDetalles();
        }

        enum Rareza_t
        {
            UnaEstrella,
            DosEstrellas,
            TresEstrellas
        }

        public class Semilla
        {
            private string dias;
            private string nombre = string.Empty;
            private float precio;
            private Rareza_t rareza;

            public string Nombre { get => nombre; set => nombre = value; }
            public float Precio { get => precio; set => precio = value; }
            internal Rareza_t Rareza { get => rareza; set => rareza = value; }

            public void MostrarDetalles()
            {
                Console.WriteLine($"Nombre: {nombre}\nPrecio: {precio}\nRareza: {rareza}");
            }
        }
    }
}
