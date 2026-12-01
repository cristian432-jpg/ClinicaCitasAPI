using ClinicaCitasAPI.DTOs;
using ClinicaCitasAPI.Models;

namespace ClinicaCitasAPI.Services;

public class CitaService : ICitaService
{
    private readonly List<Cita> _citas = new();
    private int _siguienteId = 1;

    public IEnumerable<Cita> ObtenerTodas() => _citas;

    public Cita? ObtenerPorId(int id) =>
        _citas.FirstOrDefault(c => c.Id == id);

    public Cita Crear(CrearCitaDto datos)
    {
        var cita = new Cita
        {
            Id = _siguienteId++,
            PacienteId = datos.PacienteId,
            PacienteNombre = datos.PacienteNombre,
            MedicoId = datos.MedicoId,
            MedicoNombre = datos.MedicoNombre,
            FechaHora = datos.FechaHora,
            Motivo = datos.Motivo,
            Estado = "Programada"
        };
        _citas.Add(cita);
        return cita;
    }

    public bool Actualizar(int id, CrearCitaDto datos)
    {
        var cita = ObtenerPorId(id);
        if (cita is null) return false;

        cita.PacienteId = datos.PacienteId;
        cita.PacienteNombre = datos.PacienteNombre;
        cita.MedicoId = datos.MedicoId;
        cita.MedicoNombre = datos.MedicoNombre;
        cita.FechaHora = datos.FechaHora;
        cita.Motivo = datos.Motivo;
        return true;
    }

    public bool Eliminar(int id)
    {
        var cita = ObtenerPorId(id);
        if (cita is null) return false;
        _citas.Remove(cita);
        return true;
    }
}
