using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChillValley.Clases.Semillas;

namespace ChillValley.Clases
{
    namespace Juego
    {
        internal class Plantacion
        {
            private List<Semilla> semillas;
            private List<Jugador> jugadores;

            internal List<Semilla> Semillas { get => semillas; set => semillas = value; }
            internal List<Jugador> Jugadores { get => jugadores; set => jugadores = value; }
        }
    }
}
