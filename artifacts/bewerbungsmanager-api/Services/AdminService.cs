using BewerbungsManager.Data;
using BewerbungsManager.DTOs.Admin;
using BewerbungsManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsManager.Services;

public class AdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db) => _db = db;

    public async Task<AdminStatsDto> GetStatsAsync()
    {
        var now = DateTime.UtcNow;
        var totalUsers = await _db.Users.CountAsync(u => !u.IsDeleted);
        var activeUsers = await _db.Users.CountAsync(u => u.IsActive && !u.IsDeleted);
        var totalApps = await _db.Applications.CountAsync(a => !a.IsDeleted);
        var totalDocs = await _db.Documents.CountAsync(d => !d.IsDeleted);
        var aiThisMonth = await _db.AiUsageLogs.CountAsync(a => a.CreatedAt.Month == now.Month && a.CreatedAt.Year == now.Year);
        var newUsersThisMonth = await _db.Users.CountAsync(u => !u.IsDeleted && u.CreatedAt.Month == now.Month && u.CreatedAt.Year == now.Year);

        return new AdminStatsDto(totalUsers, activeUsers, totalApps, totalDocs, aiThisMonth, newUsersThisMonth);
    }

    public async Task<PagedUsersResult> GetUsersPagedAsync(int page, int pageSize, string? search = null)
    {
        var query = _db.Users.Where(u => !u.IsDeleted).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.ToLower();
            query = query.Where(u => u.Email.Contains(s) || u.FirstName.Contains(s) || u.LastName.Contains(s));
        }

        var total = await query.CountAsync();
        var users = await query.OrderBy(u => u.LastName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var appCounts = await _db.Applications
            .Where(a => !a.IsDeleted)
            .GroupBy(a => a.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count);
        var docCounts = await _db.Documents
            .Where(d => !d.IsDeleted)
            .GroupBy(d => d.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UserId, x => x.Count);

        var items = users.Select(u => new AdminUserListDto(
            u.Id, u.FirstName, u.LastName, u.Email, u.Role, u.IsActive,
            appCounts.GetValueOrDefault(u.Id, 0),
            docCounts.GetValueOrDefault(u.Id, 0),
            u.CreatedAt, u.LastLoginAt)).ToList();

        return new PagedUsersResult(items, total);
    }

    public async Task<List<AdminUserListDto>> GetUsersAsync(string? search = null)
    {
        var result = await GetUsersPagedAsync(1, 1000, search);
        return result.Items;
    }

    public async Task<AdminUserDetailDto?> GetUserDetailAsync(Guid userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user == null) return null;

        var appCount = await _db.Applications.CountAsync(a => a.UserId == userId && !a.IsDeleted);
        var docCount = await _db.Documents.CountAsync(d => d.UserId == userId && !d.IsDeleted);
        var integrations = await _db.IntegrationAccounts.Where(i => i.UserId == userId)
            .Select(i => new IntegrationStatusDto(i.Provider, i.IsConnected, i.LastSyncAt)).ToListAsync();

        return new AdminUserDetailDto(user.Id, user.FirstName, user.LastName, user.Email, user.Role,
            user.Language, user.IsActive, appCount, docCount, integrations, user.CreatedAt, user.LastLoginAt);
    }

    public async Task<AdminUserListDto?> ToggleUserActiveAsync(Guid userId)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user == null) return null;

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = null,
            Action = user.IsActive ? "ActivateUser" : "DeactivateUser",
            EntityType = "User",
            EntityId = userId
        });

        await _db.SaveChangesAsync();
        var appCount = await _db.Applications.CountAsync(a => a.UserId == userId && !a.IsDeleted);
        var docCount = await _db.Documents.CountAsync(d => d.UserId == userId && !d.IsDeleted);
        return new AdminUserListDto(user.Id, user.FirstName, user.LastName, user.Email, user.Role, user.IsActive, appCount, docCount, user.CreatedAt, user.LastLoginAt);
    }

    public async Task<AdminUserListDto?> ChangeUserRoleAsync(Guid userId, string newRole)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user == null) return null;

        user.Role = newRole;
        user.UpdatedAt = DateTime.UtcNow;

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = null,
            Action = "ChangeRole",
            EntityType = "User",
            EntityId = userId
        });

        await _db.SaveChangesAsync();
        var appCount = await _db.Applications.CountAsync(a => a.UserId == userId && !a.IsDeleted);
        var docCount = await _db.Documents.CountAsync(d => d.UserId == userId && !d.IsDeleted);
        return new AdminUserListDto(user.Id, user.FirstName, user.LastName, user.Email, user.Role, user.IsActive, appCount, docCount, user.CreatedAt, user.LastLoginAt);
    }

    public async Task<bool> SetUserActiveAsync(Guid userId, bool isActive)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);
        if (user == null) return false;

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<PagedAuditLogsResult> GetAuditLogsPagedAsync(int page = 1, int pageSize = 50)
    {
        var total = await _db.AuditLogs.CountAsync();
        var items = await _db.AuditLogs
            .Include(l => l.User)
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new AuditLogDto(l.Id, l.UserId, l.User != null ? l.User.Email : null, l.Action, l.EntityType, l.EntityId, l.CreatedAt))
            .ToListAsync();
        return new PagedAuditLogsResult(items, total);
    }

    public async Task<List<AuditLogDto>> GetAuditLogsAsync(int page = 1, int pageSize = 50)
    {
        var result = await GetAuditLogsPagedAsync(page, pageSize);
        return result.Items;
    }

    public async Task<AiStatsDto> GetAiStatsAsync()
    {
        var logs = await _db.AiUsageLogs.ToListAsync();
        var byFeature = logs.GroupBy(l => l.Feature)
            .Select(g => new FeatureUsageDto(g.Key, g.Count()))
            .ToList();

        return new AiStatsDto(
            TotalUsage: logs.Count,
            UsageToday: logs.Count(l => l.CreatedAt.Date == DateTime.UtcNow.Date),
            UsageThisMonth: logs.Count(l => l.CreatedAt.Month == DateTime.UtcNow.Month && l.CreatedAt.Year == DateTime.UtcNow.Year),
            ByFeature: byFeature);
    }
}
