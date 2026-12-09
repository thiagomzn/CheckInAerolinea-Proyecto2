namespace CheckInWeb.Services;

// Las pantallas no trabajan con excepciones ni con códigos HTTP: reciben si salió bien,
// el mensaje que devolvió la API y el código, para distinguir 404 y 409.
public class ResultadoApi
{
    public bool Exito { get; init; }
    public string Mensaje { get; init; } = "";
    public int? Codigo { get; init; }

    public bool EsNoEncontrado => Codigo == 404;
    public bool EsConflicto => Codigo == 409;

    // Los códigos más comunes tienen un mensaje propio; el resto conserva el de la API.
    public string MensajeParaMostrar => Codigo switch
    {
        404 => string.IsNullOrWhiteSpace(Mensaje) ? "No se encontró el recurso solicitado." : Mensaje,
        409 => string.IsNullOrWhiteSpace(Mensaje) ? "La operación entra en conflicto con los datos actuales." : Mensaje,
        500 => "Ocurrió un error en el servidor. Intentá nuevamente.",
        _ => Mensaje
    };

    public static ResultadoApi Ok(string mensaje = "") => new() { Exito = true, Mensaje = mensaje };

    public static ResultadoApi Falla(string mensaje, int? codigo = null) =>
        new() { Exito = false, Mensaje = mensaje, Codigo = codigo };
}

public class ResultadoApi<T> : ResultadoApi
{
    public T? Valor { get; init; }

    public static ResultadoApi<T> Ok(T valor) => new() { Exito = true, Valor = valor };

    public static new ResultadoApi<T> Falla(string mensaje, int? codigo = null) =>
        new() { Exito = false, Mensaje = mensaje, Codigo = codigo };
}
