using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class CoverLetterTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Language { get; set; } = "de";

    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<GeneratedCoverLetter> GeneratedCoverLetters { get; set; } = new List<GeneratedCoverLetter>();
}
