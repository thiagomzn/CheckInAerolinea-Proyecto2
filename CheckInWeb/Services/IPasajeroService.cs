using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Lo que la interfaz necesita de los datos. Las páginas dependen de esta interfaz,
// no de HttpClient ni de la URL de la API.
public interface IPasajeroService
{
    Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync();
    Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id);
    Task<ResultadoApi<int>> CrearAsync(DatosPasajero datos);
    Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos);
    Task<ResultadoApi> EliminarAsync(int id);

    Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos);

    Task<ResultadoApi> AgregarEquipajeAsync(int pasajeroId, double pesoKg);
    Task<ResultadoApi> ModificarEquipajeAsync(int pasajeroId, int idEquipaje, double pesoKg);
    Task<ResultadoApi> EliminarEquipajeAsync(int pasajeroId, int idEquipaje);
}
