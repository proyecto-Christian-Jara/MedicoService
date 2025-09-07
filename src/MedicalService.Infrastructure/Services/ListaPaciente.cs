using MedicalService.Application.Dtos;
using MedicalService.Application.Repositorios;
using MedicalService.Domain.Entidades;
using MedicalService.Infrastructure.Persistence;

namespace MedicalService.Infrastructure.Services;

public class ListaPaciente : IPacienteRepositorio
{
    private readonly AppDbContext _context;

    public ListaPaciente(AppDbContext context)
    {
        _context = context;
    }
    public async Task<PacienteListadoItem?> ListarAsync(string buscar, int limit)
    {
        
        return null;

    }

    public async Task<Paciente?> ObtenerPorIdAsync(int id)
    {
        return null;

    }


}

