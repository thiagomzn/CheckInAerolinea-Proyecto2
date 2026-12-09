using CheckInWeb.Components;
using CheckInWeb.Services;
using Microsoft.Extensions.Options;

// ============================================================================
// CheckInWeb: interfaz web (Blazor Server) para la API CheckIn.
//
// Recorrido de un pedido:
//   Página (.razor) --> IPasajeroService --> PasajeroApiClient --> HTTP --> API
//
// Las páginas solo conocen IPasajeroService; acá se decide qué implementación
// se usa y cuál es la URL de la API.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// Blazor Server: los componentes se ejecutan en el servidor y el navegador recibe los
// cambios por SignalR. Por eso C# puede llamar a la API sin configurar CORS.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// La URL de la API sale de la configuración (appsettings.json, appsettings.{Entorno}.json
// o la variable de entorno Api__BaseUrl). Si falta o no es válida, la aplicación se detiene
// al arrancar con un mensaje claro, en lugar de fallar en el primer pedido.
builder.Services
    .AddOptions<ApiOptions>()
    .Bind(builder.Configuration.GetSection(ApiOptions.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddHttpClient<IPasajeroService, PasajeroApiClient>((servicios, http) =>
{
    ApiOptions opciones = servicios.GetRequiredService<IOptions<ApiOptions>>().Value;
    http.BaseAddress = new Uri(opciones.BaseUrl.TrimEnd('/') + "/");
    http.Timeout = TimeSpan.FromSeconds(10);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Los archivos estáticos se atienden antes de elegir la página.
app.MapStaticAssets();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
