using Microsoft.EntityFrameworkCore;
using BewerbungsManager.Models;

namespace BewerbungsManager.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<ApplicationTag> ApplicationTags => Set<ApplicationTag>();
    public DbSet<ApplicationAttachment> ApplicationAttachments => Set<ApplicationAttachment>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<CoverLetterTemplate> CoverLetterTemplates => Set<CoverLetterTemplate>();
    public DbSet<GeneratedCoverLetter> GeneratedCoverLetters => Set<GeneratedCoverLetter>();
    public DbSet<AiUsageLog> AiUsageLogs => Set<AiUsageLog>();
    public DbSet<IntegrationAccount> IntegrationAccounts => Set<IntegrationAccount>();
    public DbSet<IntegrationSyncLog> IntegrationSyncLogs => Set<IntegrationSyncLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.HasOne(r => r.User).WithMany(u => u.RefreshTokens).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Application>(e =>
        {
            e.HasOne(a => a.User).WithMany(u => u.Applications).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ApplicationTag>(e =>
        {
            e.HasOne(t => t.Application).WithMany(a => a.Tags).HasForeignKey(t => t.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ApplicationAttachment>(e =>
        {
            e.HasOne(a => a.Application).WithMany(ap => ap.Attachments).HasForeignKey(a => a.ApplicationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Document>(e =>
        {
            e.HasOne(d => d.User).WithMany(u => u.Documents).HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CoverLetterTemplate>(e =>
        {
            e.HasOne(c => c.User).WithMany(u => u.CoverLetterTemplates).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GeneratedCoverLetter>(e =>
        {
            e.HasOne(g => g.Template).WithMany(t => t.GeneratedCoverLetters).HasForeignKey(g => g.TemplateId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<IntegrationAccount>(e =>
        {
            e.HasOne(i => i.User).WithMany(u => u.IntegrationAccounts).HasForeignKey(i => i.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<IntegrationSyncLog>(e =>
        {
            e.HasOne(s => s.IntegrationAccount).WithMany(a => a.SyncLogs).HasForeignKey(s => s.IntegrationAccountId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.HasOne(l => l.User).WithMany(u => u.AuditLogs).HasForeignKey(l => l.UserId).IsRequired(false).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
