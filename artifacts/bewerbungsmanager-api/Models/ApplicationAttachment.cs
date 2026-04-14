using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class ApplicationAttachment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ApplicationId { get; set; }
    public Application Application { get; set; } = null!;

    [Required, MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string FileType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    [MaxLength(500)]
    public string? StoragePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
