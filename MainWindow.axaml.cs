using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace FormularioInscripcion;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        TemaToggleSwitch.IsChecked =
            Application.Current?.ActualThemeVariant == ThemeVariant.Dark;
        //Loaded espera a que la vnetana este cargada para ejecutar
        Loaded += AlCargarVentana;
    }

    private void AlCargarVentana(object? sender, RoutedEventArgs e)
    {
        //Creo un text con la fecha y lo anado a la pagina
        var etiquetaFecha = new TextBlock
        {
            Text = "Fecha de hoy: " + DateTime.Now.ToString("dd/MM/yyyy"),
            FontSize = 12
        };
        PanelCabecera.Children.Add(etiquetaFecha);

        Title = "Inscripción al curso " + DateTime.Now.Year;
    }

    private void TemaToggleSwitch_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (Application.Current is null) return;
        //Alterna el coso
        Application.Current.RequestedThemeVariant =
            TemaToggleSwitch.IsChecked == true ? ThemeVariant.Dark : ThemeVariant.Light;
    }
}