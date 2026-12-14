namespace IngresoEvento.Models;

public class Evento
{
    public int Id { get; set; }
    public string? Descripcion { get; set; }
    public string? Ubicacion { get; set; }
    public DateTime Fecha { get; set; }
}

public class Asistente
{
    public int Id { get; set; }
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public int? EventoId { get; set; }
    public DateTime? HoraIngreso { get; set; }
}
