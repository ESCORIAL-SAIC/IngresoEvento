using System.Collections.ObjectModel;
using IngresoEvento.Models;

namespace IngresoEvento.Views;

public partial class SettingsView : ContentPage
{
    private ObservableCollection<Evento>? Eventos { get; set; }
    public SettingsView()
    {
        InitializeComponent();
        Appearing += OnAppearing;
    }
    private async void OnAppearing(object? sender, EventArgs e)
    {
        ServidorLabel.Text = $"Servidor: {Settings.Url}";
        try
        {
            Eventos = new(await Settings.Api.ObtenerEventos());
            EventosPicker.ItemsSource = Eventos;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"No se pudieron cargar los eventos: {ex.Message}", "OK");
        }
    }

    private async void CambiarServidor_Clicked(object? sender, EventArgs e)
    {
        if (!await DisplayAlertAsync("Cambiar servidor", "Se vuelve a la pantalla de configuración.", "Continuar", "Cancelar")) return;
        Settings.Borrar();
        App.MostrarInicio();
    }

    private void EventosPicker_OnSelectedValueChanged(object? sender, object e)
    {
        var evento = EventosPicker.SelectedItem as Evento;
        Settings.EventoId = evento!.Id;
    }
}