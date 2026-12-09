using CheckInAerolinea.Modelos;
using Microsoft.EntityFrameworkCore;

namespace CheckInAerolinea.Persistencia
{
    // Mapea Pasajeros, Pasajes y Equipajes a SQLite. El pasaje y los equipajes son
    // "owned": no tienen identidad propia y se guardan junto con su pasajero.
    public class CheckInDbContext : DbContext
    {
        public CheckInDbContext(DbContextOptions<CheckInDbContext> options) : base(options) { }

        public DbSet<Pasajero> Pasajeros => Set<Pasajero>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pasajero>(pasajero =>
            {
                pasajero.ToTable("Pasajeros");

                // Clave primaria: SQLite la genera automáticamente (autoincremental).
                pasajero.HasKey(p => p.Id);

                pasajero.Property(p => p.Nombre).IsRequired();
                pasajero.Property(p => p.Documento).IsRequired();

                // No puede haber dos pasajeros con el mismo documento. Además de validarlo
                // en la capa de negocio, la base lo garantiza ante altas simultáneas.
                pasajero.HasIndex(p => p.Documento).IsUnique();

                // Pasaje no tiene identidad propia: es parte del pasajero (relación 1 a 1).
                // Con ToTable se guarda en su propia tabla "Pasajes", relacionada con
                // Pasajeros: la columna PasajeroId es a la vez clave y clave foránea.
                pasajero.OwnsOne(p => p.Pasaje, pasaje =>
                {
                    pasaje.ToTable("Pasajes");
                    pasaje.WithOwner().HasForeignKey("PasajeroId");

                    // Las propiedades de Pasaje son de solo lectura (sin set),
                    // por eso se declaran explícitamente: EF usa los campos privados
                    // (_tipoVuelo, _tipoTarifa, _nroVuelo) para leerlos y escribirlos.
                    pasaje.Property(x => x.TipoVuelo).HasColumnName("TipoVuelo");
                    pasaje.Property(x => x.TipoTarifa).HasColumnName("TipoTarifa");
                    pasaje.Property(x => x.NroVuelo).HasColumnName("NroVuelo");
                });

                // Los equipajes también pertenecen al pasajero (relación 1 a N):
                // se guardan en la tabla "Equipajes" con la clave foránea PasajeroId.
                pasajero.OwnsMany(p => p.Equipajes, equipaje =>
                {
                    equipaje.ToTable("Equipajes");
                    equipaje.WithOwner().HasForeignKey("PasajeroId");
                    equipaje.Property(x => x.PesoKg).HasColumnName("PesoKg");

                    // La clave del owned es (PasajeroId, Id). El Id lo asigna el servicio
                    // (no la base), así que se marca como valor propio: SQLite no admite
                    // valores generados en claves compuestas.
                    equipaje.Property(x => x.Id).ValueGeneratedNever();
                });
            });
        }
    }
}
