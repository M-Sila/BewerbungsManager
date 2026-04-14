namespace BewerbungsManager.DTOs.Dashboard;

public record UserDashboardDto(
    KpiDto Kpis,
    List<StatusBreakdownDto> StatusBreakdown,
    List<SourceBreakdownDto> SourceBreakdown,
    List<MonthlyTrendDto> MonthlyTrend,
    List<RecentApplicationDto> RecentApplications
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

public record SourceBreakdownDto(string Source, int Count);

public record MonthlyTrendDto(string Month, int Count);

public record RecentApplicationDto(
    Guid Id,
    string Company,
    string JobTitle,
    string Status,
    string Source,
    DateTime ApplicationDate
);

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
