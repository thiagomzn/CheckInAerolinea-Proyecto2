using CheckInAerolinea.Modelos;
using CheckInAerolinea.Persistencia;
using CheckInAerolinea.Services;
using Microsoft.EntityFrameworkCore;

// ============================================================================
// CheckInAPI: API REST del check-in de pasajeros.
//
// Recorrido de un pedido:
//   HTTP --> Controller --> Service --> IPasajeroRepository --> EF Core --> SQLite
//
// El controlador solo traduce HTTP; el servicio aplica las reglas de negocio y
// devuelve tuplas (éxito, mensaje); el repositorio guarda y recupera pasajeros,
// con su pasaje y sus equipajes.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// Registra los controladores (los [HttpGet], [HttpPost], etc.) y el documento OpenAPI.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Persistencia con Entity Framework Core + SQLite (archivo checkin.db).
// Conecta la interfaz IPasajeroRepository con la implementación PasajeroRepositoryEF.
string connectionString = builder.Configuration.GetConnectionString("CheckInDb")
    ?? "Data Source=checkin.db";
builder.Services.AddDbContext<CheckInDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IPasajeroRepository, PasajeroRepositoryEF>();

// Persistencia en archivo de texto: deshabilitada (se reemplazó por SQLite).
// string path = Path.Combine(AppContext.BaseDirectory, "pasajeros.txt");
// builder.Services.AddScoped<IPasajeroRepository>(_ => new PasajeroRepositoryArchivo(path));

// agrega los servicios de PasajeroService, PasajeService y EquipajeService al contenedor de servicios
builder.Services.AddScoped<PasajeroService>();
builder.Services.AddScoped<PasajeService>();
builder.Services.AddScoped<EquipajeService>();

var app = builder.Build();

// Crea checkin.db y las tablas si todavía no existen.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<CheckInDbContext>().Database.EnsureCreated();
}

// Pipeline de HTTP: en desarrollo expone el documento OpenAPI; las rutas de los
// controladores quedan publicadas con MapControllers.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// La API se publica por HTTP en desarrollo (perfil "http"). UseHttpsRedirection solo
// avisaba "Failed to determine the https port" porque no hay puerto HTTPS configurado;
// si algún día se publica con HTTPS, esta línea vuelve.
app.UseAuthorization();

app.MapControllers();

app.Run();
