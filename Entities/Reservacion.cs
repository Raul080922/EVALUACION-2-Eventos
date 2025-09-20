namespace Eventos.Entities;

public class Reservacion
{
    public int ReservacionId { get; set; }
    public int EventoId { get; set; }
    public Evento? Evento { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public int Cantidad { get; set; } = 1;
    public DateTime FechaReservacion { get; set; } = DateTime.UtcNow;
    public string Estado { get; set; } = "Activa";
}
