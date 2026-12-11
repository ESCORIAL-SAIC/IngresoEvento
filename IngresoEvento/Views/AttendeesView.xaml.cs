using System.Collections.ObjectModel;
using IngresoEvento.Models;

namespace IngresoEvento.Views;

public partial class AttendeesView
{
    private ObservableCollection<Asistente?>? Asistentes { get; set; } = [];
    public AttendeesView()
    {
        InitializeComponent();
    }

    private async void CargarAsistentes()
    {
        var eventoId = Settings.EventoId;
        if (eventoId is null)
        {
            await DisplayAlert("Error", "No se ha encontrado el evento", "OK");
            return;
        }
        try
        {
            Asistentes = await Asistente.ObtenerAsistentes((int)eventoId, Settings.SharedClient);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", $"No se pudieron cargar los asistentes: {ex.Message}", "OK");
            return;
        }
        CantidadLabel.Text = $"Cantidad de asistentes registrados: {Asistentes?.Count ?? 0}";
        ItemsListView.ItemsSource = Asistentes;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarAsistentes();
    }
    private void SearchBar_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        FiltrarAsistentes(e.NewTextValue);
    }
    private void FiltrarAsistentes(string filtro)
    {
        if (string.IsNullOrEmpty(filtro))
        {
            ItemsListView.ItemsSource = Asistentes;
        }
        else
        {
            var filtroMinusculas = filtro.ToLowerInvariant();
            var asistentesFiltrados = new ObservableCollection<Asistente?>(
                Asistentes!.Where(a =>
                    (a?.Id.ToString().Contains(filtro) ?? false) ||
                    (a?.Nombre?.Contains(filtroMinusculas, StringComparison.InvariantCultureIgnoreCase) ?? false) ||
                    (a?.Codigo?.Contains(filtroMinusculas, StringComparison.InvariantCultureIgnoreCase) ?? false)
                )
            );
            ItemsListView.ItemsSource = asistentesFiltrados;
        }
    }
}