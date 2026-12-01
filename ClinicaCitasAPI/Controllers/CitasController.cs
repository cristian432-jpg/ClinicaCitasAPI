using ClinicaCitasAPI.DTOs;
using ClinicaCitasAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaCitasAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitasController : ControllerBase
{
    private readonly ICitaService _service;

    public CitasController(ICitaService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ObtenerTodas()
    {
        return Ok(_service.ObtenerTodas());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id)
    {
        var cita = _service.ObtenerPorId(id);
        if (cita is null)
            return NotFound(new { mensaje = $"No se encontró la cita con ID {id}." });

        return Ok(cita);
    }

    [HttpPost]
    public IActionResult Crear([FromBody] CrearCitaDto datos)
    {
        var cita = _service.Crear(datos);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cita.Id }, cita);
    }

    [HttpPut("{id:int}")]
    public IActionResult Actualizar(int id, [FromBody] CrearCitaDto datos)
    {
        if (!_service.Actualizar(id, datos))
            return NotFound(new { mensaje = $"No se encontró la cita con ID {id}." });

        return Ok(_service.ObtenerPorId(id));
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id)
    {
        if (!_service.Eliminar(id))
            return NotFound(new { mensaje = $"No se encontró la cita con ID {id}." });

        return Ok(new { mensaje = "La cita fue eliminada correctamente." });
    }
}
