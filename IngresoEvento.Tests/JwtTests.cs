using System.Text;
using IngresoEvento.Models;

public class JwtTests
{
    static string Token(string payload) =>
        "h." + Convert.ToBase64String(Encoding.UTF8.GetBytes(payload)).TrimEnd('=').Replace('+', '-').Replace('/', '_') + ".s";

    [Fact]
    public void LeeUsuarioRolYVencimiento()
    {
        var exp = DateTimeOffset.UtcNow.AddHours(8).ToUnixTimeSeconds();
        var j = JwtInfo.Leer(Token($$"""{"unique_name":"admin_test","role":"1","exp":{{exp}}}"""));
        Assert.Equal("admin_test", j!.Usuario);
        Assert.Equal("1", j.Rol);
        Assert.False(j.Vencido);
    }

    [Fact]
    public void ClaimsConUriLargaYPayloadConPadding()
    {
        var exp = DateTimeOffset.UtcNow.AddMinutes(1).ToUnixTimeSeconds();
        var j = JwtInfo.Leer(Token($$"""{"http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name":"ñandú","http://schemas.microsoft.com/ws/2008/06/identity/claims/role":"2","exp":{{exp}}}"""));
        Assert.Equal("ñandú", j!.Usuario);
        Assert.Equal("2", j.Rol);
    }

    [Fact]
    public void VencidoEInvalidos()
    {
        Assert.True(JwtInfo.Leer(Token("""{"name":"x","exp":1}"""))!.Vencido);
        Assert.Null(JwtInfo.Leer(null));
        Assert.Null(JwtInfo.Leer("basura"));
        Assert.Null(JwtInfo.Leer(Token("""{"name":"x"}""")));
        Assert.Null(JwtInfo.Leer("a.%%%.c"));
    }
}
