namespace CheckInWeb.Models;

// Modelos de solo lectura que reflejan el JSON de la API.
// Las propiedades calculadas son ayudas para mostrar y evitan repetir lógica en las páginas.
public record Pasaje(string TipoVuelo, string TipoTarifa, string NroVuelo)
{
    public string TipoVueloTexto => TipoVuelo == "I" ? "Internacional" : "Nacional";
}

public record Equipaje(int Id, double PesoKg);

public record Pasajero(
    int Id,
    string Nombre,
    string Apellido,
    string Documento,
    string PasajeroFrecuente,
    Pasaje? Pasaje,
    List<Equipaje>? Equipajes)
{
    public string NombreCompleto =>
        string.IsNullOrWhiteSpace(Apellido) ? Nombre : $"{Apellido}, {Nombre}";

    public bool EsFrecuente => !string.IsNullOrWhiteSpace(PasajeroFrecuente);

    // La API siempre manda "equipajes", pero el modelo tolera que falte.
    public IReadOnlyList<Equipaje> ListaEquipajes => Equipajes ?? [];
}
