using System.Net.Http.Json;

namespace IngresoEvento.Models
{
    internal class Empleado
    {
        public string? Nombre { get; set; }
        public string? Codigo { get; set; }
        public string? NumeroDocumento { get; set; }

        public static async Task<Empleado?> ObtenerEmpleado(string dni)
        {
            try
            {
                using var r = await Settings.SharedClient.GetAsync($"api/empleado/{dni}");
                // 404 = DNI inexistente
                if (r.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
                r.EnsureSuccessStatusCode();
                return await r.Content.ReadFromJsonAsync<Empleado>();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
