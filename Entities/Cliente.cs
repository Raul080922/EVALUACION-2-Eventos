namespace Eventos.Entities;

public class Cliente
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; } = null!;
    public string Apellido { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Telefono { get; set; }
    public ICollection<Reservacion>? Reservaciones { get; set; }
}
