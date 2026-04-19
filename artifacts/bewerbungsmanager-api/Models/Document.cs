using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(260)]
    public string? FileName { get; set; }

    [MaxLength(20)]
    public string DocumentType { get; set; } = "CV";

    [MaxLength(10)]
    public string FileType { get; set; } = "pdf";

    public long FileSizeBytes { get; set; }

    [MaxLength(500)]
    public string? StoragePath { get; set; }

    public string? ExtractedText { get; set; }

    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public int Version { get; set; } = 1;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
