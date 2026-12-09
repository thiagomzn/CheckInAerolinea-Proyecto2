using System;
using System.Collections.Generic;
using System.Text;
using CheckInAerolinea.Modelos.Exceptions;

namespace CheckInAerolinea.Modelos
{
    // Equipaje de un pasajero. Solo guarda el peso; la cantidad y los límites
    // según tarifa y vuelo los aplica EquipajeService antes de crearlo.
    public class Equipaje
    {
        private double _pesoKg;
        public Equipaje(double pesoKg, int id = 0)
        {
            // El peso debe ser mayor que cero.
            if (pesoKg <= 0)
            {
                throw new DatosInvalidosException("PesoKg", "El peso del equipaje debe ser mayor a cero.");
            }
            Id = id;
            _pesoKg = pesoKg;
        }
        public int Id { get; set; }

        public double PesoKg { get { return _pesoKg; } }
    }
}
