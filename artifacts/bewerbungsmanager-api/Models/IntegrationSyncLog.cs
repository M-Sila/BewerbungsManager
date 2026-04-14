using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class IntegrationSyncLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid IntegrationAccountId { get; set; }
    public IntegrationAccount IntegrationAccount { get; set; } = null!;

    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    public int EmailsScanned { get; set; }
    public int SuggestionsFound { get; set; }

    [MaxLength(500)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
