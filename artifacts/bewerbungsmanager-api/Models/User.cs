using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Role { get; set; } = "User";

    [MaxLength(10)]
    public string Language { get; set; } = "de";

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Application> Applications { get; set; } = new List<Application>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<CoverLetterTemplate> CoverLetterTemplates { get; set; } = new List<CoverLetterTemplate>();
    public ICollection<IntegrationAccount> IntegrationAccounts { get; set; } = new List<IntegrationAccount>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
