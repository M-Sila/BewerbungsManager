namespace BewerbungsManager.DTOs.Dashboard;

public record UserDashboardDto(
    KpiDto Kpis,
    List<StatusBreakdownDto> StatusBreakdown
);

public record KpiDto(
    int TotalApplications,
    int Interviews,
    int Rejections,
    int Offers,
    int Accepted,
    int Drafts,
    int Sent
);

public record StatusBreakdownDto(string Status, int Count);

public record AdminDashboardDto(
    AdminKpiDto Kpis,
    List<UserStatsDto> TopUsers,
    List<StatusBreakdownDto> GlobalStatusBreakdown,
    List<RecentAuditLogDto> RecentAuditLogs
);

public record AdminKpiDto(
    int TotalUsers,
    int ActiveUsers,
    int TotalApplications,
    int AiUsageToday,
    int ConnectedIntegrations
);

public record UserStatsDto(
    Guid UserId,
    string FullName,
    string Email,
    int ApplicationCount,
    bool IsActive,
    DateTime? LastLoginAt
);

public record RecentAuditLogDto(
    Guid Id,
    string? UserEmail,
    string Action,
    string? EntityType,
    DateTime CreatedAt
);
