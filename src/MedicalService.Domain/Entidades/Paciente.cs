using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalService.Domain.Entidades;

[Table("pacientes")]
public class Paciente
{
    public int Id { get; set; }

    public string Nombres { get; set; } = null!;

    [Column("segundo_nombre")]
    public string? SegundoNombre { get; set; }

    [Column("apellido_paterno")]
    public string ApellidoPaterno { get; set; } = null!;

    [Column("apellido_materno")]
    public string ApellidoMaterno { get; set; } = null!;

    [Column("tipo_doc_id")]
    public short TipoDocId { get; set; }

    [Column("numero_doc")]
    public string NumeroDoc { get; set; } = null!;

    [Column("fecha_nacimiento")]
    public DateOnly FechaNacimiento { get; set; }

    [Column("genero_id")]
    public short GeneroId { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public string? Direccion { get; set; }

    [Column("referencia_direccion")]
    public string? ReferenciaDireccion { get; set; }   // ✅ mapeo agregado

    [Column("url_foto")]
    public string? UrlFoto { get; set; }

    public bool Activo { get; set; }

    [Column("fecha_creacion")]
    public DateTimeOffset FechaCreacion { get; set; }

    [Column("fecha_actualizacion")]
    public DateTimeOffset FechaActualizacion { get; set; }

    [Column("usuario_creacion")]
    public string UsuarioCreacion { get; set; } = null!;

    [Column("usuario_actualizacion")]
    public string UsuarioActualizacion { get; set; } = null!;

    [ForeignKey(nameof(TipoDocId))]
    public TipoDocumento? TipoDocumento { get; set; }

    [ForeignKey(nameof(GeneroId))]
    public Genero? Genero { get; set; }
}
