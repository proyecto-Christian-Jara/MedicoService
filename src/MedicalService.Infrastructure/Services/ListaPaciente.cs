using MedicalService.Application.Dtos;
using MedicalService.Application.Repositorios;
using MedicalService.Domain.Entidades;
using MedicalService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MedicalService.Infrastructure.Services;

public class ListaPaciente : IPacienteRepositorio
{
    private readonly AppDbContext _context;

    public ListaPaciente(AppDbContext context)
    {
        _context = context;
    }
    public async Task<IReadOnlyList<PacienteListadoItem>> ListarAsync(string? buscar, int limit, CancellationToken ct = default)
    {
        var q = _context.Pacientes
            .AsNoTracking()
            .Where(p => p.Activo); // si quieres solo activos

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();
            var pattern = $"%{buscar}%";
            q = q.Where(p =>
                EF.Functions.Like(p.Nombres, pattern) ||
                (p.SegundoNombre != null && EF.Functions.Like(p.SegundoNombre, pattern)) ||
                EF.Functions.Like(p.ApellidoPaterno, pattern) ||
                EF.Functions.Like(p.ApellidoMaterno, pattern) ||
                EF.Functions.Like(p.NumeroDoc, pattern));
        }

        return await q
            .OrderBy(p => p.ApellidoPaterno).ThenBy(p => p.Nombres)
            .Take(limit)
            .Select(p => new PacienteListadoItem(
                p.Id,
                p.Nombres,
                p.SegundoNombre,
                p.ApellidoPaterno,
                p.ApellidoMaterno,
                p.TipoDocumento != null ? p.TipoDocumento.Nombre : string.Empty, // LEFT JOIN implícito
                p.NumeroDoc,                                                     // mapea a NumeroDocumento
                p.FechaNacimiento
            ))
            .ToListAsync(ct);
    }

    public Task<Paciente?> ObtenerPorIdAsync(int id, CancellationToken ct = default)
        => _context.Pacientes.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);


}

