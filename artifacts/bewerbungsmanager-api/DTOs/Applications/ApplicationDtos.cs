using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.DTOs.Applications;

public record ApplicationListQuery(
    string? Status = null,
    string? Source = null,
    int? Year = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 20
);

public record CreateApplicationRequest(
    [Required, MaxLength(200)] string Company,
    [Required, MaxLength(200)] string JobTitle,
    [MaxLength(50)] string Source = "Other",
    [MaxLength(50)] string Status = "Draft",
    DateTime? ApplicationDate = null,
    [MaxLength(500)] string? Location = null,
    [MaxLength(2000)] string? JobUrl = null,
    string? JobDescription = null,
    string? Notes = null,
    [MaxLength(200)] string? ContactPerson = null,
    [MaxLength(200)] string? ContactEmail = null,
    List<string>? Tags = null
);

public record UpdateApplicationRequest(
    [MaxLength(200)] string? Company,
    [MaxLength(200)] string? JobTitle,
    [MaxLength(50)] string? Source,
    [MaxLength(50)] string? Status,
    DateTime? ApplicationDate,
    [MaxLength(500)] string? Location,
    [MaxLength(2000)] string? JobUrl,
    string? JobDescription,
    string? Notes,
    [MaxLength(200)] string? ContactPerson,
    [MaxLength(200)] string? ContactEmail,
    List<string>? Tags
);

public record ApplicationDto(
    Guid Id,
    string Company,
    string JobTitle,
    string Source,
    string Status,
    DateTime ApplicationDate,
    string? Location,
    string? JobUrl,
    string? JobDescription,
    string? Notes,
    string? ContactPerson,
    string? ContactEmail,
    List<string> Tags,
    int AttachmentCount,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record ApplicationDetailDto(
    Guid Id,
    string Company,
    string JobTitle,
    string Source,
    string Status,
    DateTime ApplicationDate,
    string? Location,
    string? JobUrl,
    string? JobDescription,
    string? Notes,
    string? ContactPerson,
    string? ContactEmail,
    List<string> Tags,
    List<AttachmentDto> Attachments,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record AttachmentDto(
    Guid Id,
    string FileName,
    string FileType,
    long FileSizeBytes,
    DateTime CreatedAt
);

public record PagedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
