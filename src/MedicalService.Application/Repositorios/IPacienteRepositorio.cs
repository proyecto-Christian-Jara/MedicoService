using MedicalService.Application.Dtos;
using MedicalService.Domain.Entidades;

namespace MedicalService.Application.Repositorios;

public interface IPacienteRepositorio
{
    Task<PacienteListadoItem?> ListarAsync(string buscar, int limit);

    Task<Paciente?> ObtenerPorIdAsync(int id);
}
