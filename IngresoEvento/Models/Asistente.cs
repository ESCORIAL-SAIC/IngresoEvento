using System.Collections.ObjectModel;
using Newtonsoft.Json.Linq;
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
                var response =
                    await Settings.SharedClient.GetFromJsonAsync<Asistente>(
                        $"api/evento/{eventoId}/asistente/{dni}");
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public static async Task<ObservableCollection<Asistente?>?> ObtenerAsistentes(int eventoId, HttpClient httpClient)
        {
            var response = await httpClient.GetFromJsonAsync<ObservableCollection<Asistente?>>($"api/evento/{eventoId}/asistentes");
            return response;
        }
        public static async Task<Asistente?> InsertarAsistente(Asistente? datos)
        {

            var response = await Settings.SharedClient.PostAsJsonAsync("api/asistente", datos);
            if (!response.IsSuccessStatusCode) throw new Exception("Error serializando datos.");
            var contenidoRespuesta = await response.Content.ReadAsStringAsync();
            var jsonObj = JObject.Parse(contenidoRespuesta);
            var muestreo = jsonObj["Data"]?.ToObject<Asistente>();
            return muestreo;
        }
    }
}
