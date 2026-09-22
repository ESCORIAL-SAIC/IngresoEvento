using System.Reflection;

namespace IngresoEvento;
public abstract class Settings
{
    // Endpoint desde api.local.props (no versionado). Ver api.local.props.example.
    private static readonly string ApiUrl = Meta("ApiUrl");
    private static readonly string ApiPort = Meta("ApiPort");

    public static int? EventoId { get; set; } = null;

    public static readonly HttpClient SharedClient = new()
    {
        BaseAddress = new Uri($"{ApiUrl}:{ApiPort}"),
    };

    private static string Meta(string key)
    {
        var value = typeof(Settings).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == key)?.Value;

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException(
                $"Falta '{key}'. Copiar api.local.props.example a api.local.props y completar.");

        return value;
    }
}
