using Avalonia.Controls;
using Avalonia.Interactivity;
using ChillValley.Clases.Compras;
using ChillValley.Clases.Juego;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using System.Linq;
using System.Collections.Generic;
using System;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia;
using System.Text;

namespace ChillValley;

public partial class Records : UserControl
{
    public Records()
    {
        InitializeComponent();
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
    public async Task MostrarRegistrosOrdenados()
    {
        string projectDirectory = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\.."));
        string filePath = Path.Combine(projectDirectory, "jugadores.json");

        try
        {
            // Verifica si el archivo existe
            if (File.Exists(filePath))
            {
                string jsonString = await File.ReadAllTextAsync(filePath);

                // Deserializa el JSON en una lista de objetos anónimos
                var listaJugadores = JsonSerializer.Deserialize<List<Jugador>>(jsonString);

                if (listaJugadores != null && listaJugadores.Any())
                {
                    // Ordena la lista de mayor a menor según el dinero
                    var jugadoresOrdenados = listaJugadores.OrderByDescending(j => j.Dinero).ToList();

                    // Crea un StringBuilder para concatenar el texto
                    StringBuilder registrosTexto = new StringBuilder();

                    // Concatenar los jugadores en el StringBuilder
                    foreach (var jugador in jugadoresOrdenados)
                    {
                        registrosTexto.AppendLine($"Jugador: {jugador.Nombre} {jugador.Apellido} - Oro obtenido: {jugador.Dinero}");
                    }

                    // Crear un TextBlock para mostrar el texto
                    TextBlock textBlock = new TextBlock
                    {
                        Text = registrosTexto.ToString(),
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        Width = 400,
                        Height = 400
                    };

                    // Botón para regresar
                    Button btnRegresar = new Button
                    {
                        Content = "Regresar",
                        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Bottom
                    };

                    btnRegresar.Click += (sender, e) =>
                    {
                        this.IsVisible = false;
                    };

                    StackPanel stackPanel = new StackPanel
                    {
                        Orientation = Avalonia.Layout.Orientation.Vertical
                    };

                    stackPanel.Children.Add(textBlock);
                    stackPanel.Children.Add(btnRegresar);

                    // Asigna el StackPanel como el contenido principal
                    this.Content = stackPanel;
                }
                else
                {
                    await ShowMessage("No se encontraron registros.", "Error");
                    this.IsVisible = false;
                }
            }
            else
            {
                await ShowMessage("¡No hay records registrados!", "Error");
                this.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            await ShowMessage($"Error al leer el archivo: {ex.Message}", "Error");
            this.IsVisible = false;
        }
    }
}