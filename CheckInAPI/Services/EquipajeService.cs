using CheckInAerolinea.Modelos;
using CheckInAerolinea.Modelos.Exceptions;
using CheckInAerolinea.Modelos.Requests;

namespace CheckInAerolinea.Services
{
    // Capa de negocio del equipaje: aplica las reglas del pasaje (cantidad permitida
    // según la tarifa y peso máximo según el tipo de vuelo y la posición del ítem).
    // Igual que los otros servicios, devuelve (éxito, mensaje) en vez de lanzar:
    // las excepciones de validación se atrapan acá mismo, en código propio.
    public class EquipajeService
    {
        private readonly IPasajeroRepository repositorio;

        public EquipajeService(IPasajeroRepository repositorio)
        {
            // Guarda el repositorio para consultar y actualizar pasajeros.
            this.repositorio = repositorio;
        }

        public List<Equipaje>? ObtenerEquipajes(int idPasajero)
        {
            return repositorio.ObtenerPorId(idPasajero)?.Equipajes;
        }

        public (bool exito, string mensaje) AgregarEquipaje(int idPasajero, EquipajeRequest datos)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idPasajero);
            if (pasajero is null)
            {
                return (false, $"No se encontró un pasajero con ID: {idPasajero}");
            }

            Pasaje? pasaje = pasajero.Pasaje;
            if (pasaje is null)
            {
                return (false, "El pasajero debe tener un pasaje asignado antes de poder cargar equipaje.");
            }

            List<Equipaje> existentes = pasajero.Equipajes;
            int nroItem = existentes.Count + 1;
            int cantidadMaxima = obtenerCantidadEquipaje(pasaje.TipoTarifa);

            Equipaje nuevo;
            try
            {
                // Comprueba que no se exceda la cantidad permitida.
                if (nroItem > cantidadMaxima)
                {
                    throw new CantidadExcedidaException(nroItem, cantidadMaxima, pasaje.TipoTarifa);
                }

                // Asignar un nuevo Id autoincremental
                int nuevoId = existentes.Count > 0 ? existentes.Max(e => e.Id) + 1 : 1;

                nuevo = new Equipaje(datos.PesoKg, nuevoId); // valida que el peso sea mayor a cero
                verificarPesoEquipaje(nuevo.PesoKg, nroItem, pasaje.TipoVuelo);
            }
            catch (Exception ex) when (ex is DatosException or EquipajeException)
            {
                return (false, ex.Message);
            }

            pasajero.agregarEquipaje(nuevo);

            if (!repositorio.Actualizar(pasajero))
            {
                return (false, $"No existe un pasajero con el ID: {idPasajero}");
            }

            return (true, "Equipaje agregado correctamente al pasajero.");
        }

        public (bool exito, string mensaje) ModificarEquipaje(int idPasajero, int idEquipaje, EquipajeRequest datos)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idPasajero);
            if (pasajero is null)
            {
                return (false, $"No se encontró un pasajero con ID: {idPasajero}");
            }

            Pasaje? pasaje = pasajero.Pasaje;
            if (pasaje is null)
            {
                return (false, "El pasajero debe tener un pasaje asignado antes de poder cargar equipaje.");
            }

            List<Equipaje> equipajes = pasajero.Equipajes;
            int indice = equipajes.FindIndex(e => e.Id == idEquipaje);
            if (indice < 0)
            {
                return (false, $"No se encontró un equipaje con el ID {idEquipaje} para este pasajero.");
            }

            Equipaje modificado;
            try
            {
                // El peso máximo depende de la posición del equipaje (1, 2 o 3), que no
                // cambia al modificarlo: sigue siendo el mismo ítem del pasaje.
                modificado = new Equipaje(datos.PesoKg, idEquipaje);
                verificarPesoEquipaje(modificado.PesoKg, indice + 1, pasaje.TipoVuelo);
            }
            catch (Exception ex) when (ex is DatosException or EquipajeException)
            {
                return (false, ex.Message);
            }

            equipajes[indice] = modificado;

            if (!repositorio.Actualizar(pasajero))
            {
                return (false, $"No existe un pasajero con el ID: {idPasajero}");
            }

            return (true, "Equipaje modificado correctamente.");
        }

        public (bool exito, string mensaje) EliminarEquipaje(int idPasajero, int idEquipaje)
        {
            Pasajero? pasajero = repositorio.ObtenerPorId(idPasajero);
            if (pasajero is null)
            {
                return (false, $"No se encontró un pasajero con ID: {idPasajero}");
            }

            Equipaje? equipajeAEliminar = pasajero.Equipajes.FirstOrDefault(e => e.Id == idEquipaje);
            if (equipajeAEliminar is null)
            {
                return (false, $"No se encontró un equipaje con el ID {idEquipaje} para este pasajero.");
            }

            pasajero.Equipajes.Remove(equipajeAEliminar);

            if (!repositorio.Actualizar(pasajero))
            {
                return (false, $"No existe un pasajero con el ID: {idPasajero}");
            }

            return (true, "Equipaje eliminado correctamente.");
        }

        // Solo se usan dentro de esta clase: el controlador nunca necesita saber
        // cuántos equipajes permite una tarifa ni cuál es el peso máximo.
        private int obtenerCantidadEquipaje(string tipoTarifa)
        {
            switch (tipoTarifa.ToUpper())
            {
                case "P":
                case "B":
                    return 1;
                case "F":
                    return 2;
                default: //PE
                    return 3;
            }
        }

        private void verificarPesoEquipaje(double pesoEquipaje, int nroItem, string tipoVuelo)
        {
            double pesoLimite;

            if (nroItem == 1)
            {
                //Primer item: 8kg Nacional, 10kg Internacional
                pesoLimite = (tipoVuelo == "N") ? 8.0 : 10.0;
            }
            else
            {
                //Items 2 y 3: 15kg Nacional, 23kg Internacional
                pesoLimite = (tipoVuelo == "N") ? 15.0 : 23.0;
            }

            if (pesoEquipaje > pesoLimite)
            {
                throw new PesoExcedidoException(pesoEquipaje, pesoLimite, nroItem);
            }
        }
    }
}
