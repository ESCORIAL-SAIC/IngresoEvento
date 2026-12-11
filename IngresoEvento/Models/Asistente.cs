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
        public static async Task<Asistente?> ObtenerAsistente(int eventoId, string dni)
        {
            try
            {
                using var r = await Settings.SharedClient.GetAsync($"api/evento/{eventoId}/asistente/{dni}");
                // 404 = todavía no registrado
                if (r.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
                r.EnsureSuccessStatusCode();
                return await r.Content.ReadFromJsonAsync<Asistente>();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public static async Task<ObservableCollection<Asistente?>?> ObtenerAsistentes(int eventoId, HttpClient httpClient)
        {
            using var r = await httpClient.GetAsync($"api/evento/{eventoId}/asistentes");
            // 404 = evento sin asistentes todavía
            if (r.StatusCode == System.Net.HttpStatusCode.NotFound) return [];
            r.EnsureSuccessStatusCode();
            return await r.Content.ReadFromJsonAsync<ObservableCollection<Asistente?>>();
        }
        public static async Task<Asistente?> InsertarAsistente(Asistente? datos)
        {

            var response = await Settings.SharedClient.PostAsJsonAsync("api/asistente", datos);
            if (!response.IsSuccessStatusCode) throw new Exception("Error serializando datos.");
            return await response.Content.ReadFromJsonAsync<Asistente>();
        }
    }
}
