using System.Net;
using System.Net.Http.Json;

namespace IngresoEvento.Models;

// Cliente de la API compartido por el APK y la web. El HttpClient (base, Bearer, handlers) lo pone cada app.
public class ApiClient(HttpClient http)
{
    // Token o mensaje de error (uno de los dos).
    public async Task<(string? Token, string? Error)> Login(string usuario, string clave)
    {
        try
        {
            using var r = await http.PostAsJsonAsync("api/auth/login", new { usuario, clave });
            switch (r.StatusCode)
            {
                case HttpStatusCode.OK:
                    var token = (await r.Content.ReadFromJsonAsync<LoginResp>())?.Token;
                    return string.IsNullOrEmpty(token) ? (null, "Respuesta de login inválida.") : (token, null);
                case HttpStatusCode.Unauthorized:
                    return (null, (await r.Content.ReadAsStringAsync()).Trim('"'));
                case HttpStatusCode.TooManyRequests:
                    return (null, "Demasiados intentos. Esperá un minuto.");
                case HttpStatusCode.ServiceUnavailable:
                    return (null, "Autenticación no configurada en el servidor.");
                default:
                    return (null, $"El servidor respondió {(int)r.StatusCode}.");
            }
        }
        catch (Exception ex) { return (null, "No se pudo conectar: " + ex.Message); }
    }

    private record LoginResp(string? Token);

    public async Task<List<Evento>> ObtenerEventos() =>
        await http.GetFromJsonAsync<List<Evento>>("api/evento") ?? [];

    public async Task<List<Asistente>> ObtenerAsistentes(int eventoId)
    {
        using var r = await http.GetAsync($"api/evento/{eventoId}/asistentes");
        // 404 = evento sin asistentes todavía
        if (r.StatusCode == HttpStatusCode.NotFound) return [];
        r.EnsureSuccessStatusCode();
        return await r.Content.ReadFromJsonAsync<List<Asistente>>() ?? [];
    }

    // 201 = registrado, 409 = ya ingresó (Asistente trae el existente), otro = Error con el texto del servidor.
    public async Task<(int Status, Asistente? Asistente, string? Error)> Ingresar(int eventoId, string dni)
    {
        using var r = await http.PostAsJsonAsync("api/asistente/ingresar", new { eventoId, dni });
        var status = (int)r.StatusCode;
        if (status is 201 or 409)
            return (status, await r.Content.ReadFromJsonAsync<Asistente>(), null);
        if (status is 401 or 403) return (status, null, null);
        return (status, null, (await r.Content.ReadAsStringAsync()).Trim('"'));
    }
}
