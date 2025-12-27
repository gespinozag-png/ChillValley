using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using ChillValley.Clases.Juego;
using ChillValley.Clases.Semillas;
using System.Linq;

namespace ChillValley;

public partial class InventarioControl : UserControl
{
    SemillaTomate tomate;
    SemillaZanahoria zanahoria;
    SemillaLechuga lechuga;
    public InventarioControl()
    {
        tomate = new SemillaTomate();
        zanahoria = new SemillaZanahoria();
        lechuga = new SemillaLechuga();

        InitializeComponent();
    }

    public void Volver(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        this.IsVisible = false;
    }

    public void UsarTomate(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (tomate.Cantidad >= 1)
        {
            tomate.Usado += 1;
        }
        this.IsVisible = false;
    }

    public void UsarZanahoria(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (zanahoria.Cantidad >= 1)
        {
            zanahoria.Usado += 1;
        }
        this.IsVisible = false;
    }

    public void UsarLechuga(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (lechuga.Cantidad >= 1)
        {
            lechuga.Usado += 1;
        }
        this.IsVisible = false;
    }

    public void Actualizar(SemillaTomate tomate, SemillaZanahoria zanahoria, SemillaLechuga lechuga)
    {
        this.tomate = tomate;
        this.zanahoria = zanahoria;
        this.lechuga = lechuga;

        string numeroTomate = tomate.Cantidad.ToString();
        if (numeroTomate.Length == 1) { numeroTomate = 0 + numeroTomate; }
        string[] NumerosTomate = numeroTomate.ToCharArray().Select(c => c.ToString()).ToArray();


        int valor1T = int.Parse(NumerosTomate[0]);
        int valor2T = int.Parse(NumerosTomate[1]);

        imgTomateSlot1.Source = new Bitmap(AsignarNumero(valor1T));
        imgTomateSlot2.Source = new Bitmap(AsignarNumero(valor2T));

        string numeroZanahoria = zanahoria.Cantidad.ToString();
        if (numeroZanahoria.Length == 1) { numeroZanahoria = 0 + numeroZanahoria; }
        string[] NumerosZanahoria = numeroZanahoria.ToCharArray().Select(c => c.ToString()).ToArray();


        int valor1Z = int.Parse(NumerosZanahoria[0]);
        int valor2Z = int.Parse(NumerosZanahoria[1]);

        imgZanahoriaSlot1.Source = new Bitmap(AsignarNumero(valor1Z));
        imgZanahoriaSlot2.Source = new Bitmap(AsignarNumero(valor2Z));


        string numeroLechuga = lechuga.Cantidad.ToString();
        if (numeroLechuga.Length == 1) { numeroLechuga = 0 + numeroLechuga; }
        string[] NumerosLechuga = numeroLechuga.ToCharArray().Select(c => c.ToString()).ToArray();


        int valor1L = int.Parse(NumerosLechuga[0]);
        int valor2L = int.Parse(NumerosLechuga[1]);

        imgLechugaSlot1.Source = new Bitmap(AsignarNumero(valor1L));
        imgLechugaSlot2.Source = new Bitmap(AsignarNumero(valor2L));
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
}