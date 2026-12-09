using CheckInAerolinea.Modelos;
using CheckInAerolinea.Modelos.Exceptions;
using CheckInAerolinea.Modelos.Requests;

namespace CheckInAerolinea.Services
{
    // Capa de negocio de pasajeros.
    // Como en SL2-Teoria, los errores esperados no se lanzan: cada operación devuelve
    // (éxito, mensaje) y el controlador solo decide el código HTTP. Así la excepción no
    // atraviesa código del framework y el depurador no frena en cada validación.
    public class PasajeroService
    {
        private readonly IPasajeroRepository repositorio;

        public PasajeroService(IPasajeroRepository repositorio)
        {
            // Guarda el repositorio para usarlo en las operaciones.
            this.repositorio = repositorio;
        }

        public List<Pasajero> ObtenerTodos()
        {
            return repositorio.ObtenerTodos();
        }

        public Pasajero? ObtenerPorId(int id)
        {
            return repositorio.ObtenerPorId(id);
        }

        public Pasajero? ObtenerPorDocumento(string documento)
        {
            return repositorio.ObtenerPorDocumento(documento);
        }

        public (bool exito, string mensaje, int id) Agregar(PasajeroRequest pasajero)
        {
            string documento = pasajero.Documento ?? string.Empty;

            // El constructor del modelo valida los campos obligatorios.
            Pasajero nuevoPasajero;
            try
            {
                nuevoPasajero = new Pasajero(
                    pasajero.Nombre ?? string.Empty,
                    pasajero.Apellido ?? string.Empty,
                    documento,
                    pasajero.PasajeroFrecuente ?? string.Empty
                );
            }
            catch (DatosInvalidosException ex)
            {
                return (false, $"Error al crear el pasajero: {ex.Message}", 0);
            }

            if (repositorio.ObtenerPorDocumento(documento) != null)
            {
                return (false, "Ya existe un pasajero con el mismo documento.", 0);
            }

            // Si el repositorio devuelve false fue por el índice único: otra petición
            // insertó el mismo documento entre la validación y el INSERT.
            if (!repositorio.Agregar(nuevoPasajero))
            {
                return (false, "Ya existe un pasajero con el mismo documento.", 0);
            }

            return (true, "Pasajero agregado exitosamente.", nuevoPasajero.Id);
        }

        public (bool exito, string mensaje) Actualizar(int id, PasajeroRequest pasajero)
        {
            Pasajero? existente = repositorio.ObtenerPorId(id);
            if (existente is null)
            {
                return (false, $"No existe un pasajero con el ID: {id}");
            }

            string documento = pasajero.Documento ?? string.Empty;

            // Comprueba que el documento no pertenezca a otro pasajero.
            Pasajero? documentoExistente = repositorio.ObtenerPorDocumento(documento);
            if (documentoExistente != null && documentoExistente.Id != id)
            {
                return (false, "Ya existe un pasajero con el documento proporcionado.");
            }

            Pasajero pasajeroActualizado;
            try
            {
                pasajeroActualizado = new Pasajero(
                    pasajero.Nombre ?? string.Empty,
                    pasajero.Apellido ?? string.Empty,
                    documento,
                    pasajero.PasajeroFrecuente ?? string.Empty,
                    id
                );
            }
            catch (DatosInvalidosException ex)
            {
                return (false, $"Error al actualizar el pasajero: {ex.Message}");
            }

            // Conserva el pasaje y los equipajes del pasajero.
            pasajeroActualizado.Pasaje = existente.Pasaje;
            foreach (Equipaje eq in existente.Equipajes)
            {
                pasajeroActualizado.agregarEquipaje(eq);
            }

            if (!repositorio.Actualizar(pasajeroActualizado))
            {
                // Solo puede ser un documento repetido (choque con el índice único).
                return (false, "Ya existe un pasajero con el documento proporcionado.");
            }

            return (true, "Pasajero actualizado exitosamente.");
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            if (repositorio.ObtenerPorId(id) is null)
            {
                return (false, $"No existe un pasajero con el ID: {id}");
            }

            if (!repositorio.Eliminar(id))
            {
                return (false, "Error al eliminar el pasajero del repositorio.");
            }

            return (true, "Pasajero eliminado exitosamente.");
        }
    }
}
