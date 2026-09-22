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
                var response = await Settings.SharedClient.GetFromJsonAsync<Empleado>($"api/empleado/{dni}");
                return response;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
