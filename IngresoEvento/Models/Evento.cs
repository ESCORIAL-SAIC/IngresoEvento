using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace IngresoEvento.Models;

public class Evento
{
    public int Id { get; set; }
    public string? Descripcion { get; set; }
    public string? Ubicacion { get; set; }
    public DateTime Fecha { get; set; }
    public static async Task<ObservableCollection<Evento?>?> ObtenerEventos()
    {
        var response = await Settings.SharedClient.GetFromJsonAsync<ObservableCollection<Evento?>>($"api/evento");
        return response;
    }
}