using CheckInAerolinea.Modelos;
using CheckInAerolinea.Modelos.Requests;
using CheckInAerolinea.Services;
using Microsoft.AspNetCore.Mvc;

// Expone /api/Equipaje. "[controller]" toma el nombre de esta clase sin "Controller".
[ApiController]
[Route("api/[controller]")]
public class EquipajeController : ControllerBase
{
    private readonly EquipajeService servicio;

    public EquipajeController(EquipajeService servicio)
    {
        this.servicio = servicio;
    }

    // El servicio devuelve (éxito, mensaje); el controlador lo traduce a 400.
    // Si el pasajero no existe al consultar, responde 404.

    // obtiene todos los equipajes de un pasajero existente
    [HttpGet("{idPasajero:int}")]
    public ActionResult<List<Equipaje>> ObtenerEquipajes(int idPasajero)
    {
        List<Equipaje>? equipajes = servicio.ObtenerEquipajes(idPasajero);
        return equipajes is null
            ? NotFound($"No se encontró un pasajero con ID: {idPasajero}")
            : Ok(equipajes);
    }

    // agrega un nuevo equipaje a un pasajero existente
    [HttpPost("{idPasajero:int}")]
    public ActionResult AgregarEquipaje(int idPasajero, [FromBody] EquipajeRequest datos)
    {
        var (exito, mensaje) = servicio.AgregarEquipaje(idPasajero, datos);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return StatusCode(201, mensaje);
    }

    // modifica el peso de un equipaje existente, respetando el límite del ítem
    [HttpPut("{idPasajero:int}/{idEquipaje:int}")]
    public ActionResult ModificarEquipaje(int idPasajero, int idEquipaje, [FromBody] EquipajeRequest datos)
    {
        var (exito, mensaje) = servicio.ModificarEquipaje(idPasajero, idEquipaje, datos);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }

    // elimina un equipaje de un pasajero existente
    [HttpDelete("{idPasajero:int}/{idEquipaje:int}")]
    public ActionResult EliminarEquipaje(int idPasajero, int idEquipaje)
    {
        var (exito, mensaje) = servicio.EliminarEquipaje(idPasajero, idEquipaje);
        if (!exito)
        {
            return BadRequest(mensaje);
        }
        return Ok(mensaje);
    }
}
