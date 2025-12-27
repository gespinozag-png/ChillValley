using Avalonia.Controls;
using Avalonia.Metadata;
using ChillValley.Clases.Juego;
using System;
using System.Linq;
using Avalonia.Media.Imaging;
using Avalonia.Interactivity;
using ChillValley.Clases.Semillas;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics.Contracts;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia;

namespace ChillValley
{


    public partial class GameScreen : UserControl
    {
        public Jugador jugador;
        public Juego juego;
        public SemillaTomate tomate;
        public SemillaZanahoria zanahoria;
        public SemillaLechuga lechuga;
        public CultivoSlot cultivos;

        public List<CultivoSlot?> plantaciones = new List<CultivoSlot?>(new CultivoSlot?[12]);

        public GameScreen()
        {
            InitializeComponent();
            IniciarClases();

        }

        private async Task ShowMessage(string message, string title)
        {
            // Crear la ventana de diálogo
            var dialog = new Window
            {
                Title = title,
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner, // Centrar sobre la ventana principal
                Content = new StackPanel
                {
                    Spacing = 10,
                    Margin = new Thickness(10),
                    Children =
            {
                new TextBlock
                {
                    Text = message,
                    TextWrapping = TextWrapping.Wrap,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                },
                new Button
                {
                    Content = "OK",
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                }
            }
                }
            };

            // Configurar el evento Click para cerrar el diálogo
            var button = ((Button)((StackPanel)dialog.Content).Children[1]);
            button.Click += (sender, e) => dialog.Close();

            // Mostrar el diálogo
            await dialog.ShowDialog(Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
                ? desktop.MainWindow
                : null);
        }



        private async Task GuardarDatosJugadorEnJson(Jugador jugador, string filePath)
        {
            try
            {
                List<Jugador> jugadores;

                // Verifica si el archivo existe
                if (File.Exists(filePath))
                {
                    // Lee el archivo JSON
                    string jsonString = await File.ReadAllTextAsync(filePath);
                    // Deserializa el JSON en una lista de jugadores
                    jugadores = JsonSerializer.Deserialize<List<Jugador>>(jsonString) ?? new List<Jugador>();

                    // Verifica si la lista tiene elementos y sobrescribe el oro del último jugador
                    if (jugadores.Any())
                    {
                        var ultimoJugador = jugadores.Last();  // Obtiene el último jugador en la lista
                        ultimoJugador.Dinero = jugador.Dinero; // Sobrescribe el oro (o cualquier otro dato que necesites)
                    }
                    else
                    {
                        jugadores.Add(jugador);  // Si la lista está vacía, agrega el nuevo jugador
                    }
                }
                else
                {
                    jugadores = new List<Jugador>();  // Si no existe el archivo, creamos una lista vacía
                    jugadores.Add(jugador);  // Agrega el jugador directamente si el archivo no existe
                }

                // Opciones de serialización
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true // Formato legible
                };

                // Serializar y guardar la lista de jugadores
                string jsonStringToSave = JsonSerializer.Serialize(jugadores, options);
                await File.WriteAllTextAsync(filePath, jsonStringToSave);

                // Mensaje opcional para confirmar el guardado
                await ShowMessage("Información del jugador guardada correctamente.", "Revisa la sección de records.");
            }
            catch (Exception ex)
            {
                await ShowMessage($"Error al guardar el archivo: {ex.Message}", "Error");
            }
        }






        public void IniciarClases()
        {
            jugador = new Jugador();
            tomate = new SemillaTomate();
            zanahoria = new SemillaZanahoria();
            lechuga = new SemillaLechuga();
            juego = new Juego();
            Actualizar();

            jugador.DineroCambiado += Actualizar;

            tomate.TomateCambiado += SlotsTomates;
            zanahoria.ZanahoriaCambiada += SlotsZanahorias;
            lechuga.LechugaCambiada += SlotsLechugas;
        }

        public async void Datos(Jugador jugador)
        {
            this.jugador = jugador;
            await ShowMessage($"Nombre: {this.jugador.Nombre}, Apellido: {this.jugador.Apellido}", "Verificación de campos");
        }

        private void AbrirInventario(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            
                int id = 0;
                if (e.Source is Button button)
                {
                    id = Convert.ToInt32(button.Tag);
                    juego.Id = id;
                }
            if (plantaciones[id - 1] == null)
            {
                Inventario.Actualizar(tomate, zanahoria, lechuga);
                Inventario.IsVisible = true;
            }
            else if (CultivoCrecido() == true) 
            {
                Slots();
            }
        }

        private void AbrirTienda(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Inventario.IsVisible = false;
            Tienda.Actualizar(jugador, tomate, zanahoria, lechuga);
            Tienda.IsVisible = true;
        }

        private void SlotsTomates()
        {
            int id = juego.Id;

            if (tomate.Cantidad >= 1)
            {
                if (jugador.Agua >= 1)
                {
                    cultivos = new CultivoSlot();
                    jugador.Agua -= 1;

                    tomate.Cantidad -= 1;
                    cultivos.Id = id;
                    cultivos.Nombre = "TOMATE";
                    cultivos.DiaPlantado = juego.Dia;
                    cultivos.DiaActual = juego.Dia;
                    cultivos.DiasParaCosechar = 2;

                    switch (id)
                    {
                        case 1:
                            tomate1.IsVisible = true;
                            Actualizar();
                            break;
                        case 2:
                            tomate2.IsVisible = true;
                            Actualizar();
                            break;
                        case 3:
                            tomate3.IsVisible = true;
                            Actualizar();
                            break;
                        case 4:
                            tomate4.IsVisible = true;
                            Actualizar();
                            break;
                        case 5:
                            tomate5.IsVisible = true;
                            Actualizar();
                            break;
                        case 6:
                            tomate6.IsVisible = true;
                            Actualizar();
                            break;
                        case 7:
                            tomate7.IsVisible = true;
                            Actualizar();
                            break;
                        case 8:
                            tomate8.IsVisible = true;
                            Actualizar();
                            break;
                        case 9:
                            tomate9.IsVisible = true;
                            Actualizar();
                            break;
                        case 10:
                            tomate10.IsVisible = true;
                            Actualizar();
                            break;
                        case 11:
                            tomate11.IsVisible = true;
                            Actualizar();
                            break;
                        case 12:
                            tomate12.IsVisible = true;
                            Actualizar();
                            break;
                    }
                    plantaciones[id - 1] = cultivos;
                }

            }

        }

        private void SlotsZanahorias()
        {
            int id = juego.Id;
            


            if (zanahoria.Cantidad >= 1)
            {

                if (jugador.Agua >= 2)
                {
                    cultivos = new CultivoSlot();
                    jugador.Agua -= 2;
                    zanahoria.Cantidad -= 1;
                    cultivos.Id = id;
                    cultivos.Nombre = "ZANAHORIA";
                    cultivos.DiaPlantado = juego.Dia;
                    cultivos.DiaActual = juego.Dia;
                    cultivos.DiasParaCosechar = 3;

                    switch (id)
                    {
                        case 1:
                            zanahoria1.IsVisible = true;

                            Actualizar();
                            break;
                        case 2:
                            zanahoria2.IsVisible = true;

                            Actualizar();
                            break;
                        case 3:
                            zanahoria3.IsVisible = true;

                            Actualizar();
                            break;
                        case 4:
                            zanahoria4.IsVisible = true;

                            Actualizar();
                            break;
                        case 5:
                            zanahoria5.IsVisible = true;

                            Actualizar();
                            break;
                        case 6:
                            zanahoria6.IsVisible = true;

                            Actualizar();
                            break;
                        case 7:
                            zanahoria7.IsVisible = true;

                            Actualizar();
                            break;
                        case 8:
                            zanahoria8.IsVisible = true;

                            Actualizar();
                            break;
                        case 9:
                            zanahoria9.IsVisible = true;

                            Actualizar();
                            break;
                        case 10:
                            zanahoria10.IsVisible = true;

                            Actualizar();
                            break;
                        case 11:
                            zanahoria11.IsVisible = true;

                            Actualizar();
                            break;
                        case 12:
                            zanahoria12.IsVisible = true;

                            Actualizar();
                            break;

                    }
                    plantaciones[id - 1] = cultivos;
                }

            }
        }

        private void SlotsLechugas() 
        {
            int id = juego.Id;

            if (lechuga.Cantidad >= 1)
            {

                if (jugador.Agua >= 3)
                {
                    cultivos = new CultivoSlot();
                    jugador.Agua -= 3;
                    lechuga.Cantidad -= 1;
                    cultivos.Id = id;
                    cultivos.Nombre = "LECHUGA";
                    cultivos.DiaPlantado = juego.Dia;
                    cultivos.DiaActual = juego.Dia;
                    cultivos.DiasParaCosechar = 4;

                    switch (id)
                    {
                        case 1:
                            lechuga1.IsVisible = true;

                            Actualizar();
                            break;
                        case 2:
                            lechuga2.IsVisible = true;

                            Actualizar();
                            break;
                        case 3:
                            lechuga3.IsVisible = true;

                            Actualizar();
                            break;
                        case 4:
                            lechuga4.IsVisible = true;

                            Actualizar();
                            break;
                        case 5:
                            lechuga5.IsVisible = true;

                            Actualizar();
                            break;
                        case 6:
                            lechuga6.IsVisible = true;

                            Actualizar();
                            break;
                        case 7:
                            lechuga7.IsVisible = true;

                            Actualizar();
                            break;
                        case 8:
                            lechuga8.IsVisible = true;

                            Actualizar();
                            break;
                        case 9:
                            lechuga9.IsVisible = true;

                            Actualizar();
                            break;
                        case 10:
                            lechuga10.IsVisible = true;

                            Actualizar();
                            break;
                        case 11:
                            lechuga11.IsVisible = true;

                            Actualizar();
                            break;
                        case 12:
                            lechuga12.IsVisible = true;

                            Actualizar();
                            break;
                    }
                    plantaciones[id - 1] = cultivos;
                }

            }

        }

        private void Slots()
        {
            int id = juego.Id;

            switch (id)
            {
                case 1:
                    if (tomate_crecido1.IsVisible == true)
                    {
                        tomate_crecido1.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida1.IsVisible == true)
                    {
                        zanahoria_crecida1.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida1.IsVisible == true)
                    {
                        lechuga_crecida1.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }


                break;

                case 2:
                    if (tomate_crecido2.IsVisible == true)
                    {
                        tomate_crecido2.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida2.IsVisible == true)
                    {
                        zanahoria_crecida2.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida2.IsVisible == true)
                    {
                        lechuga_crecida2.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;

                case 3:
                    if (tomate_crecido3.IsVisible == true)
                    {
                        tomate_crecido3.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida3.IsVisible == true)
                    {
                        zanahoria_crecida3.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida3.IsVisible == true)
                    {
                        lechuga_crecida3.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }

                break;
                case 4:
                    if (tomate_crecido4.IsVisible == true)
                    {
                        tomate_crecido4.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida4.IsVisible == true)
                    {
                        zanahoria_crecida4.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida4.IsVisible == true)
                    {
                        lechuga_crecida4.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 5:
                    if (tomate_crecido5.IsVisible == true)
                    {
                        tomate_crecido5.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida5.IsVisible == true)
                    {
                        zanahoria_crecida5.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida5.IsVisible == true)
                    {
                        lechuga_crecida5.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;

                case 6:
                    
                    if (tomate_crecido6.IsVisible == true)
                    {
                        tomate_crecido6.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida6.IsVisible == true)
                    {
                        zanahoria_crecida6.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida6.IsVisible == true)
                    {
                        lechuga_crecida6.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 7:
                    
                    if (tomate_crecido7.IsVisible == true)
                    {
                        tomate_crecido7.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida7.IsVisible == true)
                    {
                        zanahoria_crecida7.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida7.IsVisible == true)
                    {
                        lechuga_crecida7.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 8:
                    
                    if (tomate_crecido8.IsVisible == true)
                    {
                        tomate_crecido8.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida8.IsVisible == true)
                    {
                        zanahoria_crecida8.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida8.IsVisible == true)
                    {
                        lechuga_crecida8.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 9:
                    
                    if (tomate_crecido9.IsVisible == true)
                    {
                        tomate_crecido9.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida9.IsVisible == true)
                    {
                        zanahoria_crecida9.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida9.IsVisible == true)
                    {
                        lechuga_crecida9.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 10:
                    
                    if (tomate_crecido10.IsVisible == true)
                    {
                        tomate_crecido10.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida10.IsVisible == true)
                    {
                        zanahoria_crecida10.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida10.IsVisible == true)
                    {
                        lechuga_crecida10.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 11:
                    
                    if (tomate_crecido11.IsVisible == true)
                    {
                        tomate_crecido11.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida11.IsVisible == true)
                    {
                        zanahoria_crecida11.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida11.IsVisible == true)
                    {
                        lechuga_crecida11.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
                case 12:
                    
                    if (tomate_crecido12.IsVisible == true)
                    {
                        tomate_crecido12.IsVisible = false;
                        jugador.Dinero += 2;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (zanahoria_crecida12.IsVisible == true)
                    {
                        zanahoria_crecida12.IsVisible = false;
                        jugador.Dinero += 4;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    if (lechuga_crecida12.IsVisible == true)
                    {
                        lechuga_crecida12.IsVisible = false;
                        jugador.Dinero += 6;
                        plantaciones[id - 1] = null;

                        Actualizar();
                    }
                    break;
            }                
        }


        public bool CultivoCrecido() 
        {
            if (tomate_crecido1.IsVisible == true || tomate_crecido2.IsVisible == true || tomate_crecido3.IsVisible == true
                || tomate_crecido4.IsVisible == true || tomate_crecido5.IsVisible == true || tomate_crecido6.IsVisible == true
                || tomate_crecido7.IsVisible == true || tomate_crecido8.IsVisible == true || tomate_crecido9.IsVisible == true
                || tomate_crecido10.IsVisible == true || tomate_crecido11.IsVisible == true || tomate_crecido12.IsVisible == true)
            {
                return true;
            } 

            else if(zanahoria_crecida1.IsVisible == true || zanahoria_crecida2.IsVisible == true || zanahoria_crecida3.IsVisible == true
                || zanahoria_crecida4.IsVisible == true || zanahoria_crecida5.IsVisible == true || zanahoria_crecida6.IsVisible == true 
                || zanahoria_crecida7.IsVisible == true || zanahoria_crecida8.IsVisible == true || zanahoria_crecida9.IsVisible == true
                || zanahoria_crecida10.IsVisible == true || zanahoria_crecida11.IsVisible == true || zanahoria_crecida12.IsVisible == true)
            {
                return true; 
            }

            else if(lechuga_crecida1.IsVisible == true || lechuga_crecida2.IsVisible == true || lechuga_crecida3.IsVisible == true
                || lechuga_crecida4.IsVisible == true || lechuga_crecida5.IsVisible == true || lechuga_crecida6.IsVisible == true
                || lechuga_crecida7.IsVisible == true || lechuga_crecida8.IsVisible == true || lechuga_crecida9.IsVisible == true
                || lechuga_crecida10.IsVisible == true || lechuga_crecida11.IsVisible == true || lechuga_crecida12.IsVisible == true)
            {
                return true;
            }

            else 
            { 
                return false; 
            }
        }

        public void Reiniciar()
        {
            this.IsVisible = false;
            plantaciones = new List<CultivoSlot?>(new CultivoSlot?[12]);
            IniciarClases();

            // Se oculta cualquier semilla o planta crecida que pueda haberse quedado en la anterior instancia.

            tomate1.IsVisible = false; tomate2.IsVisible = false; tomate3.IsVisible = false; tomate4.IsVisible = false; tomate5.IsVisible = false; tomate6.IsVisible = false;
            tomate7.IsVisible = false; tomate8.IsVisible = false; tomate9.IsVisible = false; tomate10.IsVisible = false; tomate11.IsVisible = false; tomate12.IsVisible = false;
            tomate_crecido1.IsVisible = false; tomate_crecido2.IsVisible = false; tomate_crecido3.IsVisible = false; tomate_crecido4.IsVisible = false;
            tomate_crecido5.IsVisible = false; tomate_crecido6.IsVisible = false; tomate_crecido7.IsVisible = false; tomate_crecido8.IsVisible = false;
            tomate_crecido9.IsVisible = false; tomate_crecido10.IsVisible = false; tomate_crecido11.IsVisible = false; tomate_crecido12.IsVisible = false;

            zanahoria1.IsVisible = false; zanahoria2.IsVisible = false; zanahoria3.IsVisible = false; zanahoria4.IsVisible = false; zanahoria5.IsVisible = false; zanahoria6.IsVisible = false;
            zanahoria7.IsVisible = false; zanahoria8.IsVisible = false; zanahoria9.IsVisible = false; zanahoria10.IsVisible = false; zanahoria11.IsVisible = false; zanahoria12.IsVisible = false;
            zanahoria_crecida1.IsVisible = false; zanahoria_crecida2.IsVisible = false; zanahoria_crecida3.IsVisible = false; zanahoria_crecida4.IsVisible = false;
            zanahoria_crecida5.IsVisible = false; zanahoria_crecida6.IsVisible = false; zanahoria_crecida7.IsVisible = false; zanahoria_crecida8.IsVisible = false;
            zanahoria_crecida9.IsVisible = false; zanahoria_crecida10.IsVisible = false; zanahoria_crecida11.IsVisible = false; zanahoria_crecida12.IsVisible = false;

            lechuga1.IsVisible = false; lechuga2.IsVisible = false; lechuga3.IsVisible = false; lechuga4.IsVisible = false; lechuga5.IsVisible = false; lechuga6.IsVisible = false;
            lechuga7.IsVisible = false; lechuga8.IsVisible = false; lechuga9.IsVisible = false; lechuga10.IsVisible = false; lechuga11.IsVisible = false; lechuga12.IsVisible = false;
            lechuga_crecida1.IsVisible = false; lechuga_crecida2.IsVisible = false; lechuga_crecida3.IsVisible = false; lechuga_crecida4.IsVisible = false;
            lechuga_crecida5.IsVisible = false; lechuga_crecida6.IsVisible = false; lechuga_crecida7.IsVisible = false; lechuga_crecida8.IsVisible = false;
            lechuga_crecida9.IsVisible = false; lechuga_crecida10.IsVisible = false; lechuga_crecida11.IsVisible = false; lechuga_crecida12.IsVisible = false;


            Actualizar();


        }

        public void Actualizar()
        {

            string dinero = jugador.Dinero.ToString();

            if (dinero.Length == 1) 
            {
                imgMonedaSlot3.IsVisible = false;

                dinero = 0 + dinero;
                string[] partesDinero = dinero.ToCharArray().Select(c => c.ToString()).ToArray();

                int valor1D = int.Parse(partesDinero[0]);
                int valor2D = int.Parse(partesDinero[1]);

                imgMonedaSlot1.Source = new Bitmap(AsignarNumero(valor1D));
                imgMonedaSlot2.Source = new Bitmap(AsignarNumero(valor2D));
            }

            else if (dinero.Length == 2)
            {

                string[] partesDinero = dinero.ToCharArray().Select(c => c.ToString()).ToArray();
                imgMonedaSlot3.IsVisible = false;

                int valor1D = int.Parse(partesDinero[0]);
                int valor2D = int.Parse(partesDinero[1]);

                imgMonedaSlot1.Source = new Bitmap(AsignarNumero(valor1D));
                imgMonedaSlot2.Source = new Bitmap(AsignarNumero(valor2D));
            }
            else if (dinero.Length == 3)
            {

                string[] partesDinero = dinero.ToCharArray().Select(c => c.ToString()).ToArray();

                int valor1D = int.Parse(partesDinero[0]);
                int valor2D = int.Parse(partesDinero[1]);
                int valor3D = int.Parse(partesDinero[2]);

                imgMonedaSlot1.Source = new Bitmap(AsignarNumero(valor1D));
                imgMonedaSlot2.Source = new Bitmap(AsignarNumero(valor2D));
                imgMonedaSlot3.Source = new Bitmap(AsignarNumero(valor3D));

                imgMonedaSlot3.IsVisible = true;
            }


            string agua = jugador.Agua.ToString();

            if (agua.Length == 1)
            { 
                agua = 0 + agua;
                imgWaterSlot3.IsVisible = false;

                string[] partesAgua = agua.ToCharArray().Select(c => c.ToString()).ToArray();

                int valor1A = int.Parse(partesAgua[0]);
                int valor2A = int.Parse(partesAgua[1]);

                imgWaterSlot1.Source = new Bitmap(AsignarNumero(valor1A));
                imgWaterSlot2.Source = new Bitmap(AsignarNumero(valor2A));
            }

            else if (agua.Length == 2)
            {
                string[] partesAgua = agua.ToCharArray().Select(c => c.ToString()).ToArray();
                imgWaterSlot3.IsVisible = false;

                int valor1A = int.Parse(partesAgua[0]);
                int valor2A = int.Parse(partesAgua[1]);

                imgWaterSlot1.Source = new Bitmap(AsignarNumero(valor1A));
                imgWaterSlot2.Source = new Bitmap(AsignarNumero(valor2A));
            }
            else if (agua.Length == 3)
            {

                string[] partesAgua = agua.ToCharArray().Select(c => c.ToString()).ToArray();
                imgWaterSlot3.IsVisible = true;

                int valor1A = int.Parse(partesAgua[0]);
                int valor2A = int.Parse(partesAgua[1]);
                int valor3A = int.Parse(partesAgua[2]);

                imgWaterSlot1.Source = new Bitmap(AsignarNumero(valor1A));
                imgWaterSlot2.Source = new Bitmap(AsignarNumero(valor2A));
                imgWaterSlot3.Source = new Bitmap(AsignarNumero(valor3A));
                
            }

            switch (juego.Dia)
            {
                case 1:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia1.jpg");

                    break;

                case 2:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia2.jpg");

                    break;

                case 3:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia3.jpg");

                    break;

                case 4:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia4.jpg");

                    break;

                case 5:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia5.jpg");

                    break;

                case 6:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia6.jpg");

                    break;

                case 7:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia7.jpg");

                    break;

                case 8:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia8.jpg");

                    break;

                case 9:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia9.jpg");

                    break;

                case 10:
                    imgDia.Source = new Bitmap("../../../../ChillValley/Assets/dia10.jpg");

                    break;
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



        private async void AvanzarDia(object sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (juego.Dia < 10) {

                Inventario.IsVisible = false;
                juego.Dia += 1;
                jugador.Dinero += 5;
                jugador.Agua += 5;


                Actualizar();
                ActualizarCultivos();
            }

            else 
            {

                string projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\.."));
                string filePath = Path.Combine(projectDirectory, "jugadores.json");


                await GuardarDatosJugadorEnJson(jugador, filePath);
                Reiniciar();
            }
        }

        private void ActualizarCultivos()
        {
            foreach (var planta in plantaciones)
            {

                if (planta != null)
                {
                    planta.DiaActual += 1;
                    if (planta.EstaListoParaCosechar)
                    {
                        switch (planta.Id)
                        {
                            case 1:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria1.IsVisible = false;
                                    zanahoria_crecida1.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate1.IsVisible = false;
                                    tomate_crecido1.IsVisible = true;
                                }
                                else if(planta.Nombre =="LECHUGA")
                                {
                                    lechuga1.IsVisible = false;
                                    lechuga_crecida1.IsVisible = true;
                                }
                                break;
                            case 2:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria2.IsVisible = false;
                                    zanahoria_crecida2.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate2.IsVisible = false;
                                    tomate_crecido2.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga2.IsVisible = false;
                                    lechuga_crecida2.IsVisible = true;
                                }

                                break;
                            case 3:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria3.IsVisible = false;
                                    zanahoria_crecida3.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate3.IsVisible = false;
                                    tomate_crecido3.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga3.IsVisible = false;
                                    lechuga_crecida3.IsVisible = true;
                                }

                                break;
                            case 4:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria4.IsVisible = false;
                                    zanahoria_crecida4.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate4.IsVisible = false;
                                    tomate_crecido4.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga4.IsVisible = false;
                                    lechuga_crecida4.IsVisible = true;
                                }

                                break;
                            case 5:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria5.IsVisible = false;
                                    zanahoria_crecida5.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate5.IsVisible = false;
                                    tomate_crecido5.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga5.IsVisible = false;
                                    lechuga_crecida5.IsVisible = true;
                                }

                                break;
                            case 6:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria6.IsVisible = false;
                                    zanahoria_crecida6.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate6.IsVisible = false;
                                    tomate_crecido6.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga6.IsVisible = false;
                                    lechuga_crecida6.IsVisible = true;
                                }

                                break;
                            case 7:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria7.IsVisible = false;
                                    zanahoria_crecida7.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate7.IsVisible = false;
                                    tomate_crecido7.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga7.IsVisible = false;
                                    lechuga_crecida7.IsVisible = true;
                                }

                                break;
                            case 8:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria8.IsVisible = false;
                                    zanahoria_crecida8.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate8.IsVisible = false;
                                    tomate_crecido8.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga8.IsVisible = false;
                                    lechuga_crecida8.IsVisible = true;
                                }

                                break;
                            case 9:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria9.IsVisible = false;
                                    zanahoria_crecida9.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate9.IsVisible = false;
                                    tomate_crecido9.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga9.IsVisible = false;
                                    lechuga_crecida9.IsVisible = true;
                                }

                                break;
                            case 10:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria10.IsVisible = false;
                                    zanahoria_crecida10.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate10.IsVisible = false;
                                    tomate_crecido10.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga10.IsVisible = false;
                                    lechuga_crecida10.IsVisible = true;
                                }

                                break;
                            case 11:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria11.IsVisible = false;
                                    zanahoria_crecida11.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate11.IsVisible = false;
                                    tomate_crecido11.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga11.IsVisible = false;
                                    lechuga_crecida11.IsVisible = true;
                                }

                                break;
                            case 12:
                                if (planta.Nombre == "ZANAHORIA")
                                {
                                    zanahoria12.IsVisible = false;
                                    zanahoria_crecida12.IsVisible = true;
                                }
                                else if (planta.Nombre == "TOMATE")
                                {
                                    tomate12.IsVisible = false;
                                    tomate_crecido12.IsVisible = true;
                                }
                                else if (planta.Nombre == "LECHUGA")
                                {
                                    lechuga12.IsVisible = false;
                                    lechuga_crecida12.IsVisible = true;
                                }

                                break;

                        }
                    }
                }
            }
        }
    }
}
