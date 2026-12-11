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
            var eventos = await Evento.ObtenerEventos();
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
    private async Task HandleDni()
    {
        var dni = DniTextField.Text;
        DniTextField.Text = string.Empty;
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
        var asistente = await Asistente.ObtenerAsistente((int)eventoId!, dni);
        if (asistente?.Codigo != null)
            throw new InvalidOperationException("DNI registrado previamente.");
        var empleado = await Empleado.ObtenerEmpleado(dni);
        if (empleado?.NumeroDocumento is null)
            throw new InvalidOperationException("No se encontró el DNI ingresado en sistema.");
        HourLabel.Text = $"Ultimo registro ({DateTime.Now:HH:mm:ss}): ";
        NameLabel.Text = $"Nombre: {empleado.Nombre}";
        CodeLabel.Text = string.IsNullOrEmpty(empleado.Codigo) ? "" : $"Legajo: {empleado.Codigo}";
        DniLabel.Text = $"DNI: {empleado.NumeroDocumento}";
        asistente = new Asistente
        {
            Codigo = empleado.NumeroDocumento,
            Nombre = empleado.Nombre,
            EventoId = eventoId,
            // Sin offset: la columna es "timestamp without time zone" y se guarda la hora local tal cual.
            HoraIngreso = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified),
        };
        // TODO: descomentar esta línea antes de mandar a productivo
        await Asistente.InsertarAsistente(asistente);
    }
}