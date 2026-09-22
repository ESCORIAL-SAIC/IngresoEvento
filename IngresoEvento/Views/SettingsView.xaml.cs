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
        await DisplayAlertAsync(Settings.SharedClient.BaseAddress?.ToString() ?? "No API URL", "Información de la API", "OK");
        Eventos = await Evento.ObtenerEventos();
        EventosPicker.ItemsSource = Eventos;
    }

    private void EventosPicker_OnSelectedValueChanged(object? sender, object e)
    {
        var evento = EventosPicker.SelectedItem as Evento;
        Settings.EventoId = evento!.Id;
    }
}