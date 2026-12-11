namespace IngresoEvento
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MostrarInicio();
        }

        // Sin servidor configurado no se llega a la app: queda en la pantalla de configuración.
        public static void MostrarInicio()
        {
            Current!.MainPage = Settings.Configurado
                ? new AppShell()
                : new Views.ServerSetupPage();
        }
    }
}
