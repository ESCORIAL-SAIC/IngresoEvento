namespace IngresoEvento.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage() => InitializeComponent();

    protected override bool OnBackButtonPressed() => true; // bloqueante

    private async void Entrar_Clicked(object? sender, EventArgs e)
    {
        if (!EntrarButton.IsEnabled) return;
        EntrarButton.IsEnabled = false;
        Cargando.IsVisible = Cargando.IsRunning = true;
        ErrorLabel.IsVisible = false;

        var error = await Settings.Login((UsuarioEntry.Text ?? "").Trim(), ClaveEntry.Text ?? "");

        Cargando.IsVisible = Cargando.IsRunning = false;
        EntrarButton.IsEnabled = true;
        ClaveEntry.Text = "";
        if (error is not null)
        {
            ErrorLabel.Text = error;
            ErrorLabel.IsVisible = true;
            return;
        }
        Application.Current!.MainPage = new AppShell();
    }
}
