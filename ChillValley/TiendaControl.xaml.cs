using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using ChillValley.Clases.Compras;
using ChillValley.Clases.Juego;
using ChillValley.Clases.Semillas;
using System;
using System.Linq;


namespace ChillValley
{
    public partial class TiendaControl : UserControl
    {

        private Jugador jugador = new Jugador();
        public SemillaTomate tomate = new SemillaTomate();
        public SemillaZanahoria zanahoria = new SemillaZanahoria();
        public SemillaLechuga lechuga = new SemillaLechuga();
        public TiendaControl()
        {
            InitializeComponent();
        }

        public void ReiniciarTienda() 
        {
            jugador = new Jugador();
            tomate = new SemillaTomate();
            zanahoria = new SemillaZanahoria();
            lechuga = new SemillaLechuga();
        }


        public void Actualizar(Jugador jugador, SemillaTomate tomate, SemillaZanahoria zanahoria, SemillaLechuga lechuga)
        {
           
            this.jugador = jugador;
            this.tomate = tomate;
            this.zanahoria = zanahoria;
            this.lechuga = lechuga;

            string dinero = jugador.Dinero.ToString();

        
            if (dinero.Length == 3)
            {

                string[] partesDinero = dinero.ToCharArray().Select(c => c.ToString()).ToArray();

                int valor1D = int.Parse(partesDinero[0]);
                int valor2D = int.Parse(partesDinero[1]);
                int valor3D = int.Parse(partesDinero[2]);

                imgMonedaTiendaSlot1.Source = new Bitmap(AsignarNumero(valor1D));
                imgMonedaTiendaSlot2.Source = new Bitmap(AsignarNumero(valor2D));
                imgMonedaTiendaSlot3.Source = new Bitmap(AsignarNumero(valor3D));

                imgMonedaTiendaSlot3.IsVisible = true;
            }
            else if (dinero.Length == 2)
            {

                string[] partesDinero = dinero.ToCharArray().Select(c => c.ToString()).ToArray();

                imgMonedaTiendaSlot3.IsVisible = false;

                int valor1D = int.Parse(partesDinero[0]);
                int valor2D = int.Parse(partesDinero[1]);

                imgMonedaTiendaSlot1.Source = new Bitmap(AsignarNumero(valor1D));
                imgMonedaTiendaSlot2.Source = new Bitmap(AsignarNumero(valor2D));
            }


            else if (dinero.Length == 1)
            {

                dinero = 0 + dinero;

                string[] partesDinero = dinero.ToCharArray().Select(c => c.ToString()).ToArray();


                imgMonedaTiendaSlot3.IsVisible = false;

                int valor1D = int.Parse(partesDinero[0]);
                int valor2D = int.Parse(partesDinero[1]);

                imgMonedaTiendaSlot1.Source = new Bitmap(AsignarNumero(valor1D));
                imgMonedaTiendaSlot2.Source = new Bitmap(AsignarNumero(valor2D));

            }
        }



        private void ComprarT(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (jugador.Dinero >= 1)
            {

                jugador.Dinero -= 1;
                tomate.Cantidad += 1;

                Actualizar(jugador, tomate, zanahoria, lechuga);
            }
        }

        private void ComprarA(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (jugador.Dinero >= 5)
            {
                jugador.Agua += 15;
                jugador.Dinero -= 5;

                Actualizar(jugador, tomate, zanahoria, lechuga);
            }
        }

        private void ComprarZ(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (jugador.Dinero >= 2)
            {

                zanahoria.Cantidad += 1;
                jugador.Dinero -= 2;

                Actualizar(jugador, tomate, zanahoria, lechuga);
            }
        }

        private void ComprarL(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (jugador.Dinero >= 3)
            {
                lechuga.Cantidad += 1;
                jugador.Dinero -= 3;

                Actualizar(jugador, tomate, zanahoria, lechuga);
            }
        }
        private string AsignarNumero(int valor)
        {
            string rutaImagen = valor switch
            {
                0 => "../../../../ChillValley/Assets/cero.png",
                1 => "../../../../ChillValley/Assets/one.png",
                2 => "../../../../ChillValley/Assets/two.png",
                3 => "../../../../ChillValley/Assets/three.png",
                4 => "../../../../ChillValley/Assets/four.png",
                5 => "../../../../ChillValley/Assets/five.png",
                6 => "../../../../ChillValley/Assets/six.png",
                7 => "../../../../ChillValley/Assets/seven.png",
                8 => "../../../../ChillValley/Assets/eight.png",
                9 => "../../../../ChillValley/Assets/nine.png"
            };

            return rutaImagen;
        }

        private void CerrarTienda(object? sender, RoutedEventArgs e) 
        {

            this.IsVisible = false;
           
            
        }
    }
}
