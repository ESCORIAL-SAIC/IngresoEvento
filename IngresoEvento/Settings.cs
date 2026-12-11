using System.Net;
using System.Reflection;

namespace IngresoEvento;
public abstract class Settings
{
    private const string UrlKey = "api_url";

    public static int? EventoId { get; set; } = null;

    // URL guardada en el dispositivo; vacía = falta configurar (pantalla bloqueante).
    public static string Url { get; private set; } = Preferences.Default.Get(UrlKey, "");
    public static bool Configurado => !string.IsNullOrWhiteSpace(Url);

    public static HttpClient SharedClient { get; private set; } = Configurado ? Crear(Url) : new();

    // Sugerencia inicial: api.local.props (no versionado), si existe.
    public static string UrlSugerida
    {
        get
        {
            if (Configurado) return Url;
            var url = Meta("ApiUrl");
            var port = Meta("ApiPort");
            return string.IsNullOrWhiteSpace(url) ? "http://" : string.IsNullOrWhiteSpace(port) ? url : $"{url}:{port}";
        }
    }

    // Los endpoints ya llevan "api/": un "/api" final duplicaba el prefijo (404).
    private static string Normalizar(string url)
    {
        url = url.Trim().TrimEnd('/');
        return url.EndsWith("/api", StringComparison.OrdinalIgnoreCase) ? url[..^4] : url;
    }

    private static HttpClient Crear(string url) =>
        new() { BaseAddress = new Uri(Normalizar(url) + "/"), Timeout = TimeSpan.FromSeconds(15) };

    // null = OK, si no el mensaje de error.
    public static async Task<string?> Probar(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || (u.Scheme != "http" && u.Scheme != "https"))
            return "URL inválida. Ejemplo: http://servidor:50000";
        try
        {
            using var c = Crear(url);
            using var r = await c.GetAsync("api/evento");
            // 404 = sin eventos cargados, pero la API responde
            return r.IsSuccessStatusCode || r.StatusCode == HttpStatusCode.NotFound
                ? null : $"El servidor respondió {(int)r.StatusCode}.";
        }
        catch (Exception ex) { return "No se pudo conectar: " + ex.Message; }
    }

    public static void Guardar(string url)
    {
        url = Normalizar(url);
        Preferences.Default.Set(UrlKey, url);
        Url = url;
        SharedClient = Crear(url);
        EventoId = null;
    }

    public static void Borrar()
    {
        Preferences.Default.Remove(UrlKey);
        Url = "";
        EventoId = null;
    }

    private static string Meta(string key) =>
        typeof(Settings).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == key)?.Value ?? "";
}
