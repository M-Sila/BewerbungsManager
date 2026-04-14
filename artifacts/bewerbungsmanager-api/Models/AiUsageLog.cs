using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class AiUsageLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    [Required, MaxLength(50)]
    public string Feature { get; set; } = string.Empty;

    public int TokensUsed { get; set; }

    [MaxLength(50)]
    public string Model { get; set; } = string.Empty;

    public bool Success { get; set; } = true;

    [MaxLength(500)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
