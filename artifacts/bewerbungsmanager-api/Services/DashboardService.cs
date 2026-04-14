using BewerbungsManager.Data;
using BewerbungsManager.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsManager.Services;

public class DashboardService
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db) => _db = db;

    public async Task<UserDashboardDto> GetUserDashboardAsync(Guid userId)
    {
        var apps = await _db.Applications
            .Include(a => a.Attachments)
            .Where(a => a.UserId == userId && !a.IsDeleted)
            .ToListAsync();

        var kpis = new KpiDto(
            TotalApplications: apps.Count,
            Interviews: apps.Count(a => a.Status == "Interview"),
            Rejections: apps.Count(a => a.Status == "Rejected"),
            Offers: apps.Count(a => a.Status == "Offer"),
            Accepted: apps.Count(a => a.Status == "Accepted"),
            Drafts: apps.Count(a => a.Status == "Draft"),
            Sent: apps.Count(a => a.Status == "Sent")
        );

        var recentApplications = apps
            .OrderByDescending(a => a.ApplicationDate)
            .ThenByDescending(a => a.CreatedAt)
            .Select(a => new ApplicationCardDto(
                a.Id,
                a.Company,
                a.JobTitle,
                a.Source,
                a.Status,
                a.ApplicationDate,
                a.Location,
                a.Attachments.Count
            ))
            .ToList();

        return new UserDashboardDto(kpis, recentApplications);
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var users = await _db.Users.Where(u => !u.IsDeleted).ToListAsync();
        var apps = await _db.Applications.Where(a => !a.IsDeleted).ToListAsync();
        var aiUsageToday = await _db.AiUsageLogs.CountAsync(a => a.CreatedAt.Date == DateTime.UtcNow.Date);
        var connectedIntegrations = await _db.IntegrationAccounts.CountAsync(i => i.IsConnected);

        var kpis = new AdminKpiDto(
            TotalUsers: users.Count,
            ActiveUsers: users.Count(u => u.IsActive),
            TotalApplications: apps.Count,
            AiUsageToday: aiUsageToday,
            ConnectedIntegrations: connectedIntegrations
        );

        var topUsers = users
            .Select(u => new UserStatsDto(
                u.Id, $"{u.FirstName} {u.LastName}", u.Email,
                apps.Count(a => a.UserId == u.Id),
                u.IsActive, u.LastLoginAt))
            .OrderByDescending(u => u.ApplicationCount)
            .Take(10)
            .ToList();

        var globalStatusBreakdown = apps
            .Where(a => !string.IsNullOrWhiteSpace(a.Status))
            .GroupBy(a => a.Status)
            .Select(g => new ApplicationStatusBreakdownDto(g.Key, g.Count()))
            .OrderByDescending(s => s.Count)
            .ToList();

        var recentLogs = await _db.AuditLogs
            .Include(l => l.User)
            .OrderByDescending(l => l.CreatedAt)
            .Take(20)
            .Select(l => new RecentAuditLogDto(l.Id, l.User != null ? l.User.Email : null, l.Action, l.EntityType, l.CreatedAt))
            .ToListAsync();

        return new AdminDashboardDto(kpis, topUsers, globalStatusBreakdown, recentLogs);
    }
}
