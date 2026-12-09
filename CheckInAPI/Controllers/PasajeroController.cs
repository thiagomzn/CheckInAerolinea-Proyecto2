using CheckInAerolinea.Modelos;
using CheckInAerolinea.Modelos.Requests;
using CheckInAerolinea.Services;
using Microsoft.AspNetCore.Mvc;

// Expone /api/Pasajero. "[controller]" toma el nombre de esta clase sin "Controller".
[ApiController]
[Route("api/[controller]")]
public class PasajeroController : ControllerBase
{
    private readonly PasajeroService servicio;

    // constructor, se instancia cada vez que llega una peticion HTTP
    // el pasajeroService es inyectado por el framework de ASP.NET Core
    public PasajeroController(PasajeroService servicio)
    {
        this.servicio = servicio;
    }

    // Los controladores solo traducen el resultado del servicio: 404 si no existe,
    // BadRequest con el mensaje si la operación falla, 200/201 si sale bien.

    [HttpGet]
    public ActionResult<List<Pasajero>> ObtenerTodos()
    {
        // Devuelve todos los pasajeros registrados.
        return Ok(servicio.ObtenerTodos());
    }

    // obtiene un pasajero por su id, si no existe responde 404
    [HttpGet("{id:int}")]
    public ActionResult<Pasajero> ObtenerPorId(int id)
    {
        Pasajero? pasajero = servicio.ObtenerPorId(id);
        return pasajero is null
            ? NotFound($"No existe un pasajero con el ID: {id}")
            : Ok(pasajero);
    }

    // obtiene un pasajero por su documento, si no existe responde 404
    [HttpGet("documento/{documento}")]
    public ActionResult<Pasajero> ObtenerPorDocumento(string documento)
    {
        Pasajero? pasajero = servicio.ObtenerPorDocumento(documento);
        return pasajero is null
            ? NotFound($"No existe un pasajero con el documento: {documento}")
            : Ok(pasajero);
    }

    // agrega un nuevo pasajero
    [HttpPost]
    public ActionResult Agregar([FromBody] PasajeroRequest pasajero)
    {
        var (exito, mensaje, id) = servicio.Agregar(pasajero);
        if (!exito)
        {
            return BadRequest(mensaje);
        }

        // 201 + cabecera Location con la URL del pasajero creado, y el Id en el cuerpo
        // para que el cliente no tenga que volver a listar para saber cuál se creó.
        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id },
            new { id, mensaje });
    }

    // actualiza un pasajero existente
    [HttpPut("{id:int}")]
    public ActionResult Actualizar(int id, [FromBody] PasajeroRequest pasajero)
    {
        var (exito, mensaje) = servicio.Actualizar(id, pasajero);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }

    // elimina un pasajero existente
    [HttpDelete("{id:int}")]
    public ActionResult Eliminar(int id)
    {
        var (exito, mensaje) = servicio.Eliminar(id);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }
}
