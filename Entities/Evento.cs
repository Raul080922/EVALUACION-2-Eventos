namespace Eventos.Entities;

public class Evento
{
    public int EventoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public DateTime Fecha { get; set; }
    public string? Ubicacion { get; set; }
    public ICollection<Reservacion>? Reservaciones { get; set; }
}
