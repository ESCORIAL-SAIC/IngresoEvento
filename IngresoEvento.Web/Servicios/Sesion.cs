using System.Net.Http.Headers;
using System.Security.Claims;
using IngresoEvento.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace IngresoEvento.Web.Servicios;

// Token en localStorage (sobrevive al cierre; vence solo a las 8 h por el claim exp).
public class Sesion(IJSRuntime js) : AuthenticationStateProvider
{
    const string Clave = "token";
    JwtInfo? _info;
    string? _token;
    bool _leido;

    public string? Token => _token;
    public string? Usuario => _info?.Usuario;
    int? _evento;
    // Evento elegido: se recuerda entre recargas (ponytail: por navegador, no por usuario).
    public int? EventoId
    {
        get => _evento;
        set
        {
            _evento = value;
            _ = value is null ? js.InvokeVoidAsync("localStorage.removeItem", "evento") : js.InvokeVoidAsync("localStorage.setItem", "evento", value.ToString());
        }
    }

    async Task Cargar()
    {
        if (_leido) return;
        _token = await js.InvokeAsync<string?>("localStorage.getItem", Clave);
        _info = JwtInfo.Leer(_token);
        if (_info is null || _info.Vencido) { _info = null; _token = null; await js.InvokeVoidAsync("localStorage.removeItem", Clave); }
        _evento = int.TryParse(await js.InvokeAsync<string?>("localStorage.getItem", "evento"), out var ev) ? ev : null;
        _leido = true;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        await Cargar();
        var id = _info is null ? new ClaimsIdentity()
            : new ClaimsIdentity([new Claim(ClaimTypes.Name, _info.Usuario ?? ""), new Claim(ClaimTypes.Role, _info.Rol ?? "")], "jwt");
        return new AuthenticationState(new ClaimsPrincipal(id));
    }

    public async Task Iniciar(string token)
    {
        await js.InvokeVoidAsync("localStorage.setItem", Clave, token);
        _token = token; _info = JwtInfo.Leer(token); _leido = true;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task Cerrar()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", Clave);
        _token = null; _info = null; _leido = true; EventoId = null;
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}

// Bearer en todas las llamadas; 401 = sesión vencida/inválida -> login. 403 = sin permiso.
public class AuthHandler(Sesion sesion, NavigationManager nav) : DelegatingHandler
{
    public static event Action<string>? Aviso;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        await sesion.GetAuthenticationStateAsync();
        if (sesion.Token is { } t) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", t);
        var r = await base.SendAsync(request, ct);
        var esLogin = request.RequestUri?.AbsolutePath.EndsWith("/auth/login", StringComparison.OrdinalIgnoreCase) == true;
        if (r.StatusCode == System.Net.HttpStatusCode.Unauthorized && !esLogin)
        {
            await sesion.Cerrar();
            nav.NavigateTo("login");
        }
        else if (r.StatusCode == System.Net.HttpStatusCode.Forbidden)
            Aviso?.Invoke("No tenés permiso");
        return r;
    }
}
