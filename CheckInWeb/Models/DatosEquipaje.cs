using System.ComponentModel.DataAnnotations;

namespace CheckInWeb.Models;

// Lo que completa el usuario al agregar o modificar un equipaje.
// El límite real de peso lo decide la API según la tarifa y la posición del ítem.
public class DatosEquipaje
{
    [Range(0.01, 100, ErrorMessage = "El peso debe ser mayor a cero.")]
    public double PesoKg { get; set; }

    public static DatosEquipaje Desde(Equipaje equipaje) => new()
    {
        PesoKg = equipaje.PesoKg
    };
}
