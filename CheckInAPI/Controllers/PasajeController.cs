using CheckInAerolinea.Modelos;
using CheckInAerolinea.Modelos.Requests;
using CheckInAerolinea.Services;
using Microsoft.AspNetCore.Mvc;

// Expone /api/Pasaje. "[controller]" toma el nombre de esta clase sin "Controller".
[ApiController]
[Route("api/[controller]")]
public class PasajeController : ControllerBase
{
    private readonly PasajeService servicio;

    public PasajeController(PasajeService servicio)
    {
        this.servicio = servicio;
    }

    // El servicio devuelve (éxito, mensaje); el controlador lo traduce a 404 o 400.

    [HttpGet("{idPasajero:int}")]
    public ActionResult<Pasaje> ObtenerPasaje(int idPasajero)
    {
        Pasaje? pasaje = servicio.ObtenerPasaje(idPasajero);
        return pasaje is null
            ? NotFound($"El pasajero con ID {idPasajero} no existe o no tiene un pasaje asignado.")
            : Ok(pasaje);
    }

    // agrega un nuevo pasaje a un pasajero existente
    [HttpPost("{idPasajero:int}")]
    public ActionResult AgregarPasaje(int idPasajero, [FromBody] PasajeRequest datos)
    {
        var (exito, mensaje) = servicio.AgregarPasaje(idPasajero, datos);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return StatusCode(201, mensaje);
    }

    // elimina el pasaje de un pasajero existente
    [HttpDelete("{idPasajero:int}")]
    public ActionResult EliminarPasaje(int idPasajero)
    {
        var (exito, mensaje) = servicio.EliminarPasaje(idPasajero);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }
}
