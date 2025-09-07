// MedicalService.API/Controllers/PacientesController.cs
using MedicalService.Application.Dtos;
using MedicalService.Application.Repositorios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // <- aquí está StatusCodes

namespace MedicalService.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class PacientesController : ControllerBase
{
    private readonly IPacienteRepositorio _repo;

    public PacientesController(IPacienteRepositorio repo) => _repo = repo;

    /// <summary>Lista pacientes (búsqueda opcional)</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PacienteListadoItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] string buscar = "",
        [FromQuery] int limit = 20,
        CancellationToken ct = default)
    {
        var items = await _repo.ListarAsync(buscar, limit, ct);
        return Ok(items);
    }

    /// <summary>Obtiene un paciente por Id</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId([FromRoute] int id, CancellationToken ct = default)
    {
        var paciente = await _repo.ObtenerPorIdAsync(id, ct);
        return paciente is null ? NotFound() : Ok(paciente);
    }
}
