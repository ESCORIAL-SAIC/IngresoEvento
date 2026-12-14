using System.Collections.ObjectModel;
using System.Net.Http.Json;

namespace IngresoEvento.Models
{
    internal class Asistente
    {
        public int Id { get; set;  }
        public string? Codigo { get; set; }
        public string? Nombre { get; set; }
        public int? EventoId { get; set; }
        public DateTime? HoraIngreso { get; set; }
        public static async Task<ObservableCollection<Asistente?>?> ObtenerAsistentes(int eventoId, HttpClient httpClient)
        {
            using var r = await httpClient.GetAsync($"api/evento/{eventoId}/asistentes");
            // 404 = evento sin asistentes todavía
            if (r.StatusCode == System.Net.HttpStatusCode.NotFound) return [];
            r.EnsureSuccessStatusCode();
            return await r.Content.ReadFromJsonAsync<ObservableCollection<Asistente?>>();
        }
        // 201 = registrado, 409 = ya ingresó (Asistente trae el existente), otro = Error con el texto del servidor.
        public static async Task<(int Status, Asistente? Asistente, string? Error)> Ingresar(int eventoId, string dni)
        {
            using var r = await Settings.SharedClient.PostAsJsonAsync("api/asistente/ingresar", new { eventoId, dni });
            var status = (int)r.StatusCode;
            if (status is 201 or 409)
                return (status, await r.Content.ReadFromJsonAsync<Asistente>(), null);
            if (status is 401 or 403) return (status, null, null);
            return (status, null, (await r.Content.ReadAsStringAsync()).Trim('"'));
        }
    }
}
