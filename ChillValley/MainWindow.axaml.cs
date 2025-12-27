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

namespace ChillValley
{

    public partial class MainWindow : Window
    {
        private UserControl menuPrincipal;

        public MainWindow()
        {
            InitializeComponent();
            menuPrincipal = this.Content as UserControl;
        }

        private void IniciarJuego(object sender, RoutedEventArgs e)
        {
            Gameplay.IsVisible = true;
            Login.IsVisible = true;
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

        private async void BtnRecords_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            VentanaRecords.IsVisible = true;
            VentanaRecords.MostrarRegistrosOrdenados();
        }


    }
}