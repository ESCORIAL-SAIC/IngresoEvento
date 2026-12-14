using IngresoEvento.Models;

namespace IngresoEvento.Views;

public partial class EntranceView
{
    public EntranceView()
    {
        InitializeComponent();
        Appearing += OnAppearing;
    }

    private async void OnAppearing(object? sender, EventArgs e)
    {
        if (Settings.EventoId is null) return;
        try
        {
            var eventos = await Settings.Api.ObtenerEventos();
            Title = eventos?.FirstOrDefault(ev => ev?.Id == Settings.EventoId)?.Descripcion ?? Title;
        }
        catch (Exception) { /* el titulo es decorativo: no cerrar la app */ }
    }
    private async void SubmitButton_Clicked(object sender, EventArgs e)
    {
        if (Settings.EventoId is null)
        {
            await DisplayAlert("Error", "Se debe seelccionar un evento", "OK");
            return;
        }
        await HandleDni();
    }
    private bool _busy;
    private async Task HandleDni()
    {
        if (_busy) return;
        var dni = (DniTextField.Text ?? "").Trim();
        DniTextField.Text = string.Empty;
        _busy = true;
        SubmitButton.IsEnabled = DniTextField.IsEnabled = false;
        try
        {
            if (dni.Contains('@'))
            {
                dni = dni.Split('@')[5];
            }
            else
            {
                await CargarAsistente(dni);
            }
        }
        catch (ArgumentNullException argumentNullException)
        {
            await DisplayAlert("Error en argumentos.", argumentNullException.Message, "OK");
        }
        catch (InvalidOperationException invalidOperationException)
        {
            await DisplayAlert("Error en operación.", invalidOperationException.Message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Excepción no controlada.\n" + ex.Message, "OK");
        }
        finally
        {
            _busy = false;
            SubmitButton.IsEnabled = DniTextField.IsEnabled = true;
        }
    }
    private async Task CargarAsistente(string dni)
    {
        if (string.IsNullOrEmpty(dni))
            throw new ArgumentNullException(nameof(dni), "El campo DNI no puede estar vacío");
        var eventoId = Settings.EventoId;
        if (eventoId is null)
        {
            await DisplayAlert("Error", "Se debe seleccionar un evento", "OK");
            return;
        }
        var (status, asistente, error) = await Settings.Api.Ingresar((int)eventoId, dni);
        if (status is 401 or 403) return; // lo maneja el handler global
        if (asistente is null)
            throw new InvalidOperationException(error);
        var hora = asistente.HoraIngreso;
        HourLabel.Text = $"Ultimo registro ({hora:HH:mm:ss}): ";
        NameLabel.Text = $"Nombre: {asistente.Nombre}";
        DniLabel.Text = $"DNI: {dni}";
        CodeLabel.Text = "";
        if (status == 409)
            await DisplayAlert("Aviso", $"Ya ingresó: {asistente.Nombre}\n{hora:dd/MM/yyyy HH:mm:ss}", "OK");
    }
}
