using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class GeneratedCoverLetter
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public Guid? TemplateId { get; set; }
    public CoverLetterTemplate? Template { get; set; }

    public Guid? ApplicationId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Status { get; set; } = "Draft";

    public bool IsAiGenerated { get; set; } = false;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
