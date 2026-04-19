using System.ComponentModel.DataAnnotations;

namespace BewerbungsManager.DTOs.Documents;

public record DocumentDto(
    Guid Id,
    string Title,
    string? FileName,
    string DocumentType,
    string FileType,
    long FileSizeBytes,
    bool IsDefault,
    int Version,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateDocumentRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(20)] string DocumentType = "CV",
    [MaxLength(10)] string FileType = "pdf",
    long FileSizeBytes = 0
);

public record CoverLetterTemplateDto(
    Guid Id,
    string Title,
    string Content,
    string Language,
    bool IsDefault,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateCoverLetterTemplateRequest(
    [Required, MaxLength(200)] string Title,
    [Required] string Content,
    [MaxLength(50)] string Language = "de"
);

public record UpdateCoverLetterTemplateRequest(
    [MaxLength(200)] string? Title,
    string? Content,
    [MaxLength(50)] string? Language
);

public record GeneratedCoverLetterDto(
    Guid Id,
    Guid? TemplateId,
    Guid? ApplicationId,
    string Title,
    string Content,
    string Status,
    bool IsAiGenerated,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateGeneratedCoverLetterRequest(
    [Required, MaxLength(200)] string Title,
    [Required] string Content,
    Guid? TemplateId = null,
    Guid? ApplicationId = null,
    bool IsAiGenerated = false
);

public record AiCoverLetterRequest(
    Guid? TemplateId = null,
    string? JobInfo = null,
    string? CvText = null
);

public record AiAnalyzeRequest(string Content);
public record AiImproveRequest(string Content);
public record AiGenerateRequest(string? JobInfo = null, Guid? DocumentId = null);
