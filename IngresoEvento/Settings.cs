namespace IngresoEvento;
public abstract class Settings
{
    private const string? ApiUrl = "http://192.168.21.114";
    private const string? ApiPort = "44325";
    public static int? EventoId { get; set; } = null;

    public static readonly HttpClient SharedClient = new()
    {
        BaseAddress = new Uri($"{ApiUrl}:{ApiPort}"),
    };
}