using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChillValley
{
    internal class Controlador
    {
        public GameScreen GameplayControl { get; set; }
        public TiendaControl TiendaControl { get; set; }

        public Controlador()
        {
            GameplayControl = new GameScreen();
            TiendaControl = new TiendaControl();
        }

        public void ActualizarGameplay()
        {
        }



    }
}
