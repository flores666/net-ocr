using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetOcr.Models;

public class FunctionRow
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid ImportJobId { get; set; }

    public ImportJob? ImportJob { get; set; }

    [MaxLength(256)]
    public string? OrganizationCode { get; set; }

    [MaxLength(256)]
    public string? StructuralUnitCode { get; set; }

    [MaxLength(2048)]
    public string? FunctionDescription { get; set; }

    [Column(TypeName = "jsonb")]
    public string DataJson { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}
