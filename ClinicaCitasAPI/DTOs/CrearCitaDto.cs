using System.ComponentModel.DataAnnotations;

namespace ClinicaCitasAPI.DTOs;

public class CrearCitaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID del paciente debe ser mayor que cero.")]
    public int PacienteId { get; set; }

    [Required, StringLength(80, MinimumLength = 3)]
    public string PacienteNombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "El ID del médico debe ser mayor que cero.")]
    public int MedicoId { get; set; }

    [Required, StringLength(80, MinimumLength = 3)]
    public string MedicoNombre { get; set; } = string.Empty;

    [Required]
    public DateTime FechaHora { get; set; }

    [Required, StringLength(200, MinimumLength = 5)]
    public string Motivo { get; set; } = string.Empty;
}
