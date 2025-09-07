using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalService.Domain.Entidades;

[Table("tipos_Documento")]
public class TipoDocumento
{
    public short Id { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
}
