using CheckInAerolinea.Modelos;
using CheckInAerolinea.Modelos.Exceptions;
using CheckInAerolinea.Modelos.Requests;

namespace CheckInAerolinea.Services
{
    // Capa de negocio del pasaje (relación 1 a 1 con el pasajero).
    // Se llama PasajeService y no CheckInService porque solo maneja el pasaje:
    // el check-in completo lo componen también PasajeroService y EquipajeService.
    // Igual que PasajeroService, devuelve (éxito, mensaje) en vez de lanzar excepciones.
    public class PasajeService
    {
        private readonly IPasajeroRepository repositorio;

        public PasajeService(IPasajeroRepository repositorio)
        {
            // Guarda el repositorio para consultar y actualizar pasajeros.
            this.repositorio = repositorio;
        }

        public Pasaje? ObtenerPasaje(int idpasajero)
        {
            return repositorio.ObtenerPorId(idpasajero)?.Pasaje;
        }

        public (bool exito, string mensaje) AgregarPasaje(int idpasajero, PasajeRequest datos)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idpasajero);
            if (pasajero is null)
            {
                return (false, $"No existe un pasajero con el ID: {idpasajero}");
            }

            // El constructor de Pasaje valida tipo de vuelo, tarifa y número de vuelo.
            Pasaje nuevo;
            try
            {
                nuevo = new Pasaje(
                    datos.TipoVuelo ?? string.Empty,
                    datos.TipoTarifa ?? string.Empty,
                    datos.NroVuelo ?? string.Empty
                );
            }
            catch (DatosInvalidosException ex)
            {
                return (false, $"Error al agregar el pasaje: {ex.Message}");
            }

            pasajero.Pasaje = nuevo;

            if (!repositorio.Actualizar(pasajero))
            {
                return (false, $"No existe un pasajero con el ID: {idpasajero}");
            }

            return (true, "Pasaje agregado correctamente al pasajero.");
        }

        public (bool exito, string mensaje) EliminarPasaje(int idpasajero)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idpasajero);
            if (pasajero is null)
            {
                return (false, $"No existe un pasajero con el ID: {idpasajero}");
            }

            if (pasajero.Pasaje is null)
            {
                return (false, $"El pasajero con ID {idpasajero} no tiene un pasaje asignado.");
            }

            pasajero.Pasaje = null;

            // Regla de negocio: los equipajes dependen del pasaje, porque sus límites
            // salen de la tarifa y del tipo de vuelo. Sin pasaje no hay reglas que
            // aplicar, así que se eliminan junto con él.
            pasajero.Equipajes.Clear();

            if (!repositorio.Actualizar(pasajero))
            {
                return (false, $"No existe un pasajero con el ID: {idpasajero}");
            }

            return (true, "Pasaje eliminado correctamente.");
        }
    }
}
