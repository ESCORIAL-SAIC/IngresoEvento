using System.Text.Json;

namespace IngresoEvento.Models;

// Solo para la UI: no verifica la firma (la seguridad real es del servidor).
public record JwtInfo(string? Usuario, string? Rol, DateTimeOffset Vence)
{
    public bool Vencido => Vence <= DateTimeOffset.UtcNow;

    public static JwtInfo? Leer(string? token)
    {
        var partes = token?.Split('.');
        if (partes is not { Length: 3 }) return null;
        try
        {
            var b64 = partes[1].Replace('-', '+').Replace('_', '/');
            b64 = b64.PadRight(b64.Length + (4 - b64.Length % 4) % 4, '=');
            using var doc = JsonDocument.Parse(Convert.FromBase64String(b64));
            var p = doc.RootElement;
            string? Texto(params string[] claves) =>
                claves.Select(c => p.TryGetProperty(c, out var v) ? v.ToString() : null).FirstOrDefault(v => v is not null);
            if (!p.TryGetProperty("exp", out var exp) || !exp.TryGetInt64(out var seg)) return null;
            return new JwtInfo(
                Texto("name", "unique_name", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"),
                Texto("role", "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"),
                DateTimeOffset.FromUnixTimeSeconds(seg));
        }
        catch (Exception) { return null; }
    }
}
