using Avalonia.Controls;
using Avalonia.Interactivity;
using ChillValley.Clases.Juego;
using ChillValley;
using System;
using Avalonia;
using System.Threading.Tasks;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using ChillValley.Clases;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace ChillValley
{
    public partial class Login : UserControl
    {

        Jugador jugador;
        Usuario usuario;
        public Login()
        {
            InitializeComponent();
        }

        //Método para poder mostrar una ventana de error.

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
                }
                else
                {
                    jugadores = new List<Jugador>(); // Si no existe el archivo, creamos una lista vacía
                }

                jugadores.Add(jugador);

                // Opciones de serialización
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true // Formato legible
                };

                // Serializar y guardar la lista de jugadores
                string jsonStringToSave = JsonSerializer.Serialize(jugadores, options);
                await File.WriteAllTextAsync(filePath, jsonStringToSave);

            }
            catch (Exception ex)
            {
                await ShowMessage($"Error al guardar el archivo: {ex.Message}", "Error");
            }
        }


        private async void Btn_Guardar(object sender, RoutedEventArgs e)
        {
            jugador = new Jugador();
            try
            {
                // Validar que los campos no estén vacíos
                if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                    string.IsNullOrWhiteSpace(tbApellido.Text) ||
                    string.IsNullOrWhiteSpace(cpFechaNacimiento.Text))
                {
                    throw new ArgumentException("Todos los campos son obligatorios.");
                }

                // Validar que la fecha sea válida
                string[] array = cpFechaNacimiento.Text.Split('/');
                if (array.Length != 3 ||
                    !int.TryParse(array[0], out int day) ||
                    !int.TryParse(array[1], out int month) ||
                    !int.TryParse(array[2], out int year))
                {
                    throw new FormatException("La fecha de nacimiento debe estar en el formato DD/MM/YYYY.");
                }

                jugador.Nombre = tbNombre.Text.Trim();
                jugador.Apellido = tbApellido.Text.Trim();
                jugador.FechaNacimiento = new DateTime(year, month, day);

                string projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\.."));
                string filePath = Path.Combine(projectDirectory, "jugadores.json");

                await GuardarDatosJugadorEnJson(jugador, filePath);

                this.IsVisible = false; 
            }
            catch (ArgumentException ex)
            {
                await ShowMessage($"Error: {ex.Message}", "Campos vacíos");
            }
            catch (FormatException ex)
            {
                await ShowMessage($"Error: {ex.Message}", "Formato incorrecto");
            }
            catch (Exception ex)
            {
                await ShowMessage($"Error inesperado: {ex.Message}", "Error");
            }

            
        }
    }

}

