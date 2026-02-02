using System.ComponentModel.DataAnnotations;

namespace NetOcr.Models;

public class ImportJob
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(512)]
    public string FileName { get; set; } = string.Empty;

    public ImportStatus Status { get; set; } = ImportStatus.Pending;

    [MaxLength(2048)]
    public string? ErrorMessage { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public ICollection<FunctionRow> Rows { get; set; } = new List<FunctionRow>();
}
