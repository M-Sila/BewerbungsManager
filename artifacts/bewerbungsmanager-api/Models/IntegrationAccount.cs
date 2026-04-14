using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class IntegrationAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(50)]
    public string Provider { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? Email { get; set; }

    public bool IsConnected { get; set; } = false;
    public bool ConsentGiven { get; set; } = false;

    public DateTime? LastSyncAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<IntegrationSyncLog> SyncLogs { get; set; } = new List<IntegrationSyncLog>();
}
