namespace IngresoEvento.Views;

public partial class ServerSetupPage : ContentPage
{
    public ServerSetupPage()
    {
        InitializeComponent();
        UrlEntry.Text = Settings.UrlSugerida;
    }

    protected override bool OnBackButtonPressed() => true; // bloqueante

    private async void Guardar_Clicked(object? sender, EventArgs e)
    {
        var url = (UrlEntry.Text ?? "").Trim();
        GuardarButton.IsEnabled = false;
        Cargando.IsVisible = Cargando.IsRunning = true;
        ErrorLabel.IsVisible = false;

        var error = await Settings.Probar(url);

        Cargando.IsVisible = Cargando.IsRunning = false;
        GuardarButton.IsEnabled = true;
        if (error is not null)
        {
            ErrorLabel.Text = error;
            ErrorLabel.IsVisible = true;
            return;
        }
        Settings.Guardar(url);
        App.MostrarInicio();
    }
}
