namespace MedicalService.Domain.Entidades;

public class TipoDocumento
{
    public short Id { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
}
