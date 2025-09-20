using Microsoft.EntityFrameworkCore;
using Eventos.Entities;

namespace Eventos.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Reservacion> Reservaciones => Set<Reservacion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().HasIndex(c => c.Email).IsUnique();
        base.OnModelCreating(modelBuilder);
    }
}
