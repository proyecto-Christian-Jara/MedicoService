namespace MedicalService.Application.Dtos;

public sealed record PacienteListadoItem(
    int Id,
    string Nombres,
    string? SegundoNombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string TipoDocumento,
    string NumeroDocumento,
    DateOnly FechaNacimiento
);
