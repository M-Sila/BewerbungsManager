namespace BewerbungsManager.DTOs.Admin;

public record AdminUserListDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    bool IsActive,
    int ApplicationCount,
    int DocumentCount,
    DateTime CreatedAt,
    DateTime? LastLoginAt
);

public record AdminUserDetailDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    string Language,
    bool IsActive,
    int ApplicationCount,
    int DocumentCount,
    List<IntegrationStatusDto> Integrations,
    DateTime CreatedAt,
    DateTime? LastLoginAt
);

public record IntegrationStatusDto(
    string Provider,
    bool IsConnected,
    DateTime? LastSyncAt
);

public record AdminStatsDto(
    int TotalUsers,
    int ActiveUsers,
    int TotalApplications,
    int TotalDocuments,
    int AiRequestsThisMonth,
    int NewUsersThisMonth
);

public record AuditLogDto(
    Guid Id,
    Guid? UserId,
    string? UserEmail,
    string Action,
    string? EntityType,
    Guid? EntityId,
    DateTime CreatedAt
);

public record AiStatsDto(
    int TotalUsage,
    int UsageToday,
    int UsageThisMonth,
    List<FeatureUsageDto> ByFeature
);

public record FeatureUsageDto(string Feature, int Count);

public record PagedUsersResult(List<AdminUserListDto> Items, int Total);

public record PagedAuditLogsResult(List<AuditLogDto> Items, int Total);
