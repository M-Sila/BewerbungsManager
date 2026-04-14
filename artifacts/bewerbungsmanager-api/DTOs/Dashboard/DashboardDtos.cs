namespace BewerbungsManager.DTOs.Dashboard;

public record UserDashboardDto(
    KpiDto Kpis,
    List<ApplicationCardDto> Applications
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

public record ApplicationCardDto(
    Guid Id,
    string Company,
    string JobTitle,
    string Source,
    string Status,
    DateTime ApplicationDate,
    string? Location,
    int AttachmentCount
);

public record AdminDashboardDto(
    AdminKpiDto Kpis,
    List<UserStatsDto> TopUsers,
    List<ApplicationStatusBreakdownDto> GlobalStatusBreakdown,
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

public record ApplicationStatusBreakdownDto(
    string Status,
    int Count
);
