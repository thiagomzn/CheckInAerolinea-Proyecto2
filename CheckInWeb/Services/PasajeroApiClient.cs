using System.Net.Http.Json;
using System.Text.Json;
using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Habla con la API real y traduce las respuestas HTTP a ResultadoApi.
// Las páginas no saben nada de HTTP: solo reciben éxito, mensaje y código.
public class PasajeroApiClient : IPasajeroService
{
    private const string MensajeSinConexion = "No se pudo conectar con el servidor. Intente nuevamente.";

    private readonly HttpClient http;

    public PasajeroApiClient(HttpClient http)
    {
        this.http = http;
    }

    public Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync() =>
        Intentar(async () =>
        {
            HttpResponseMessage respuesta = await http.GetAsync("api/Pasajero");
            if (!respuesta.IsSuccessStatusCode)
            {
                return ResultadoApi<List<Pasajero>>.Falla(
                    await LeerMensaje(respuesta), (int)respuesta.StatusCode);
            }

            var lista = await respuesta.Content.ReadFromJsonAsync<List<Pasajero>>() ?? new();
            return ResultadoApi<List<Pasajero>>.Ok(lista);
        });

    public Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id) =>
        Intentar(async () =>
        {
            HttpResponseMessage respuesta = await http.GetAsync($"api/Pasajero/{id}");
            if (!respuesta.IsSuccessStatusCode)
            {
                return ResultadoApi<Pasajero>.Falla(
                    await LeerMensaje(respuesta), (int)respuesta.StatusCode);
            }

            var pasajero = await respuesta.Content.ReadFromJsonAsync<Pasajero>();
            return pasajero is null
                ? ResultadoApi<Pasajero>.Falla("La API devolvió una respuesta vacía.")
                : ResultadoApi<Pasajero>.Ok(pasajero);
        });

    public Task<ResultadoApi<int>> CrearAsync(DatosPasajero datos) =>
        Intentar(async () =>
        {
            HttpResponseMessage respuesta = await http.PostAsJsonAsync("api/Pasajero", datos);
            if (!respuesta.IsSuccessStatusCode)
            {
                return ResultadoApi<int>.Falla(
                    await LeerMensaje(respuesta), (int)respuesta.StatusCode);
            }

            // El alta devuelve {"id":1,"mensaje":"..."}; se lee solo el id.
            using JsonDocument documento = JsonDocument.Parse(
                await respuesta.Content.ReadAsStringAsync());
            int id = documento.RootElement.GetProperty("id").GetInt32();
            return ResultadoApi<int>.Ok(id);
        });

    public Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos) =>
        Intentar(async () => await Resultado(
            await http.PutAsJsonAsync($"api/Pasajero/{id}", datos)));

    public Task<ResultadoApi> EliminarAsync(int id) =>
        Intentar(async () => await Resultado(await http.DeleteAsync($"api/Pasajero/{id}")));

    public Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos) =>
        Intentar(async () => await Resultado(
            await http.PostAsJsonAsync($"api/Pasaje/{pasajeroId}", datos)));

    public Task<ResultadoApi> AgregarEquipajeAsync(int pasajeroId, double pesoKg) =>
        Intentar(async () => await Resultado(
            await http.PostAsJsonAsync($"api/Equipaje/{pasajeroId}", new { pesoKg })));

    public Task<ResultadoApi> ModificarEquipajeAsync(int pasajeroId, int idEquipaje, double pesoKg) =>
        Intentar(async () => await Resultado(
            await http.PutAsJsonAsync($"api/Equipaje/{pasajeroId}/{idEquipaje}", new { pesoKg })));

    public Task<ResultadoApi> EliminarEquipajeAsync(int pasajeroId, int idEquipaje) =>
        Intentar(async () => await Resultado(
            await http.DeleteAsync($"api/Equipaje/{pasajeroId}/{idEquipaje}")));

    // ---- Lo común a todas las operaciones ----

    private static async Task<ResultadoApi> Resultado(HttpResponseMessage respuesta)
    {
        string mensaje = await LeerMensaje(respuesta);
        return respuesta.IsSuccessStatusCode
            ? ResultadoApi.Ok(mensaje)
            : ResultadoApi.Falla(mensaje, (int)respuesta.StatusCode);
    }

    // La API responde los errores como texto plano; si no hay cuerpo, se arma un mensaje.
    private static async Task<string> LeerMensaje(HttpResponseMessage respuesta)
    {
        string texto = await respuesta.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(texto))
        {
            return texto;
        }

        return respuesta.IsSuccessStatusCode
            ? ""
            : $"La API respondió con el código {(int)respuesta.StatusCode}.";
    }

    // Si la API no responde o devuelve algo que no es JSON, se convierte en un resultado
    // con mensaje en lugar de dejar que explote la pantalla.
    private static async Task<ResultadoApi<T>> Intentar<T>(Func<Task<ResultadoApi<T>>> pedido)
    {
        try
        {
            return await pedido();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ResultadoApi<T>.Falla(MensajeSinConexion);
        }
    }

    private static async Task<ResultadoApi> Intentar(Func<Task<ResultadoApi>> pedido)
    {
        try
        {
            return await pedido();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ResultadoApi.Falla(MensajeSinConexion);
        }
    }
}
