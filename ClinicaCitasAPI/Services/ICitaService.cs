using ClinicaCitasAPI.DTOs;
using ClinicaCitasAPI.Models;

namespace ClinicaCitasAPI.Services;

public interface ICitaService
{
    IEnumerable<Cita> ObtenerTodas();
    Cita? ObtenerPorId(int id);
    Cita Crear(CrearCitaDto datos);
    bool Actualizar(int id, CrearCitaDto datos);
    bool Eliminar(int id);
}
