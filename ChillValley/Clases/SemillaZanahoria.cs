using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley.Clases
{
    namespace Semillas
    {
        public class SemillaZanahoria : Semilla
        {
            private int cantidad;
            private int usado;

            public event Action? ZanahoriaCambiada;

            public int Usado
            {
                get => usado;
                set
                {
                    if (usado != value)
                    {
                        usado = value;
                        ZanahoriaCambiada?.Invoke();
                    }
                }
            }
            public int Cantidad
            { get => cantidad; set => cantidad = value; }

            public SemillaZanahoria() { cantidad = 0; }
        }
    }
}
