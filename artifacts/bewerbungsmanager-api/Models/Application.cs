using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class Application
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(200)]
    public string Company { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Source { get; set; } = "Other";

    [MaxLength(50)]
    public string Status { get; set; } = "Draft";

    public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Location { get; set; }

    [MaxLength(2000)]
    public string? JobUrl { get; set; }

    public string? JobDescription { get; set; }

    public string? Notes { get; set; }

    [MaxLength(200)]
    public string? ContactPerson { get; set; }

    [MaxLength(200)]
    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ApplicationTag> Tags { get; set; } = new List<ApplicationTag>();
    public ICollection<ApplicationAttachment> Attachments { get; set; } = new List<ApplicationAttachment>();
}
