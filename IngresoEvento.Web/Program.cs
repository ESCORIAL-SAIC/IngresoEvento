using IngresoEvento.Models;
using IngresoEvento.Web;
using IngresoEvento.Web.Servicios;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped<Sesion>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<Sesion>());
builder.Services.AddAuthorizationCore();
// Mismo origen: rutas relativas "api/..." contra eventos.escorial.com.ar (la base es "/", no el prefijo /ingreso).
builder.Services.AddScoped(sp => new ApiClient(new HttpClient(
    new AuthHandler(sp.GetRequiredService<Sesion>(), sp.GetRequiredService<NavigationManager>()) { InnerHandler = new HttpClientHandler() })
    { BaseAddress = new Uri(new Uri(builder.HostEnvironment.BaseAddress), "/") }));

await builder.Build().RunAsync();
