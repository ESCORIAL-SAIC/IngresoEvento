using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace IngresoEvento;
public abstract class Settings
{
    private const string UrlKey = "api_url";

    public static int? EventoId { get; set; } = null;

    // URL guardada en el dispositivo; vacía = falta configurar (pantalla bloqueante).
    public static string Url { get; private set; } = Preferences.Default.Get(UrlKey, "");
    public static bool Configurado => !string.IsNullOrWhiteSpace(Url);

    public static HttpClient SharedClient { get; private set; } = Configurado ? Crear(Url) : new();

    public static string UrlSugerida => Configurado ? Url : "https://";

    // Los endpoints ya llevan "api/": un "/api" final duplicaba el prefijo (404).
    private static string Normalizar(string url)
    {
        url = url.Trim().TrimEnd('/');
        return url.EndsWith("/api", StringComparison.OrdinalIgnoreCase) ? url[..^4] : url;
    }

    private static HttpClient Crear(string url) =>
        new(new AuthHandler { InnerHandler = new HttpClientHandler() })
        { BaseAddress = new Uri(Normalizar(url) + "/"), Timeout = TimeSpan.FromSeconds(15) };

    // 401 = sesión vencida/inválida: volver al login. 403 = sin permiso.
    private sealed class AuthHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var r = await base.SendAsync(request, ct);
            var esLogin = request.RequestUri?.AbsolutePath.EndsWith("/auth/login", StringComparison.OrdinalIgnoreCase) == true;
            if (r.StatusCode == HttpStatusCode.Unauthorized && !esLogin)
                MainThread.BeginInvokeOnMainThread(() => { CerrarSesion(); App.MostrarInicio(); });
            else if (r.StatusCode == HttpStatusCode.Forbidden)
                MainThread.BeginInvokeOnMainThread(async () =>
                    await (Application.Current?.MainPage?.DisplayAlert("Error", "No tenés permiso", "OK") ?? Task.CompletedTask));
            return r;
        }
    }

    // Token solo en memoria.
    public static bool Autenticado => SharedClient.DefaultRequestHeaders.Authorization is not null;

    public static void CerrarSesion() => SharedClient.DefaultRequestHeaders.Authorization = null;

    // null = OK, si no el mensaje de error.
    public static async Task<string?> Login(string usuario, string clave)
    {
        try
        {
            using var r = await SharedClient.PostAsJsonAsync("api/auth/login", new { usuario, clave });
            switch (r.StatusCode)
            {
                case HttpStatusCode.OK:
                    var token = (await r.Content.ReadFromJsonAsync<LoginResp>())?.Token;
                    if (string.IsNullOrEmpty(token)) return "Respuesta de login inválida.";
                    SharedClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    return null;
                case HttpStatusCode.Unauthorized:
                    return (await r.Content.ReadAsStringAsync()).Trim('"');
                case HttpStatusCode.TooManyRequests:
                    return "Demasiados intentos. Esperá un minuto.";
                case HttpStatusCode.ServiceUnavailable:
                    return "Autenticación no configurada en el servidor.";
                default:
                    return $"El servidor respondió {(int)r.StatusCode}.";
            }
        }
        catch (Exception ex) { return "No se pudo conectar: " + ex.Message; }
    }

    private record LoginResp(string? Token);

    // null = OK, si no el mensaje de error.
    public static async Task<string?> Probar(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var u) || (u.Scheme != "http" && u.Scheme != "https"))
            return "URL inválida. Ejemplo: https://eventos.escorial.com.ar";
        try
        {
            using var c = Crear(url);
            using var r = await c.GetAsync("api/evento");
            // 404 = sin eventos; 401/403 = API responde pero exige login
            return r.IsSuccessStatusCode || r.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden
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
        CerrarSesion();
        EventoId = null;
    }
}
