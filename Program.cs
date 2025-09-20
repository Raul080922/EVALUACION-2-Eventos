using Eventos.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Activar CORS para que Angular pueda usar esta API
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Configurar EF Core con SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=eventos.db"));

var app = builder.Build();

// Crear base de datos automáticamente y añadir datos de prueba
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.Eventos.Any())
    {
        db.Eventos.Add(new Eventos.Entities.Evento
        {
            Nombre = "Concierto Rock",
            Descripcion = "Banda local",
            Fecha = DateTime.UtcNow.AddMonths(1),
            Ubicacion = "Auditorio"
        });

        db.Clientes.Add(new Eventos.Entities.Cliente
        {
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana@example.com"
        });

        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
