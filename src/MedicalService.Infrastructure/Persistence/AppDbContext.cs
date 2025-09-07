using Microsoft.EntityFrameworkCore;
using MedicalService.Domain.Entidades;

namespace MedicalService.Infrastructure.Persistence;

    public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Genero> Generos { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<TipoDocumento> TipoDocumentos { get; set; }
}

