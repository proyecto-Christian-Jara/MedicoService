using MedicalService.Application.Dtos;
using MedicalService.Domain.Entidades;

namespace MedicalService.Application.Repositorios;

public interface IPacienteRepositorio
{
    Task<IReadOnlyList<PacienteListadoItem>> ListarAsync(string buscar, int limit, CancellationToken ct = default);

    Task<Paciente?> ObtenerPorIdAsync(int id, CancellationToken ct = default);
}
