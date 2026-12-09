using CheckInAerolinea.Modelos;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CheckInAerolinea.Persistencia
{
    // Implementación de IPasajeroRepository que persiste en SQLite usando Entity Framework Core.
    // Cumple el mismo contrato que PasajeroRepositoryArchivo, por eso los servicios
    // y controladores no necesitan saber cuál se está usando.
    public class PasajeroRepositoryEF : IPasajeroRepository
    {
        // SQLITE_CONSTRAINT: código con el que SQLite rechaza un INSERT/UPDATE que
        // viola una restricción (en este modelo, el índice único del documento).
        private const int ErrorRestriccionSqlite = 19;

        private readonly CheckInDbContext context;

        public PasajeroRepositoryEF(CheckInDbContext context)
        {
            // El contexto lo inyecta el contenedor de dependencias (ver Program.cs).
            this.context = context;
        }

        // AsNoTracking: EF no "sigue" los objetos que devuelve la consulta.
        // Así el repositorio se comporta igual que el de archivo (devuelve copias) y
        // los cambios se guardan solo al llamar a Actualizar.
        // Pasaje y Equipajes son tipos owned: EF los trae siempre junto al pasajero.
        public List<Pasajero> ObtenerTodos()
        {
            return context.Pasajeros.AsNoTracking().ToList();
        }

        public Pasajero? ObtenerPorId(int Id)
        {
            return context.Pasajeros.AsNoTracking().FirstOrDefault(p => p.Id == Id);
        }

        public Pasajero? ObtenerPorDocumento(string documento)
        {
            return context.Pasajeros.AsNoTracking().FirstOrDefault(p => p.Documento == documento);
        }

        public bool Agregar(Pasajero pasajero)
        {
            try
            {
                // No hace falta calcular el Id: lo genera la base de datos.
                context.Pasajeros.Add(pasajero);
                context.SaveChanges(); // acá se ejecuta el INSERT
                return true;
            }
            catch (DbUpdateException ex) when (EsDocumentoDuplicado(ex))
            {
                // Otra petición insertó el mismo documento entre la validación del
                // servicio y este INSERT. false = duplicado, no error de la base.
                return false;
            }
        }

        public bool Actualizar(Pasajero pasajero)
        {
            // Se trae el pasajero "seguido" por EF (sin AsNoTracking), con su Pasaje y equipajes.
            Pasajero? existente = context.Pasajeros.Find(pasajero.Id);
            if (existente == null)
            {
                return false; // No se encontró el pasajero a actualizar
            }

            try
            {
                // Copia los datos simples (Nombre, Apellido, Documento, ...) al pasajero de la base.
                context.Entry(existente).CurrentValues.SetValues(pasajero);

                // Al reemplazar el Pasaje, EF decide qué hacer en la tabla Pasajes:
                // INSERT si antes no tenía, UPDATE si tenía uno, DELETE si ahora es null.
                existente.Pasaje = pasajero.Pasaje;

                // Los equipajes son una colección owned: se reemplaza entera
                // (se borran los que había y se insertan los de la lista recibida).
                existente.Equipajes.Clear();
                foreach (Equipaje equipaje in pasajero.Equipajes)
                {
                    existente.agregarEquipaje(equipaje);
                }

                context.SaveChanges(); // acá se ejecutan los INSERT/UPDATE/DELETE
                return true;
            }
            catch (DbUpdateException ex) when (EsDocumentoDuplicado(ex))
            {
                // El documento nuevo ya pertenece a otro pasajero.
                return false;
            }
        }

        public bool Eliminar(int id)
        {
            Pasajero? pasajero = context.Pasajeros.Find(id);
            if (pasajero == null)
            {
                return false; // No se encontró el pasajero a eliminar
            }

            context.Pasajeros.Remove(pasajero);
            context.SaveChanges(); // acá se ejecuta el DELETE (con su pasaje y equipajes)
            return true;
        }

        // true solo si la falla es el índice único del documento. Cualquier otro error
        // de la base (disco, bloqueo, corrupción) sigue de largo y termina en un 500.
        private static bool EsDocumentoDuplicado(DbUpdateException ex)
        {
            return ex.InnerException is SqliteException { SqliteErrorCode: ErrorRestriccionSqlite };
        }
    }
}
