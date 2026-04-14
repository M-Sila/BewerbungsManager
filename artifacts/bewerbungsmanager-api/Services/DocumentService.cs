using BewerbungsManager.Data;
using BewerbungsManager.DTOs.Documents;
using BewerbungsManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsManager.Services;

public class DocumentService
{
    private readonly AppDbContext _db;

    public DocumentService(AppDbContext db) => _db = db;

    public async Task<List<DocumentDto>> GetDocumentsAsync(Guid userId, string? documentType = null)
    {
        var q = _db.Documents.Where(d => d.UserId == userId && !d.IsDeleted);
        if (!string.IsNullOrWhiteSpace(documentType))
            q = q.Where(d => d.DocumentType == documentType);

        return await q.OrderByDescending(d => d.CreatedAt)
            .Select(d => MapToDto(d)).ToListAsync();
    }

    public async Task<DocumentDto> CreateDocumentAsync(Guid userId, CreateDocumentRequest request)
    {
        var existingCount = await _db.Documents.CountAsync(d => d.UserId == userId && d.DocumentType == request.DocumentType && !d.IsDeleted);

        var doc = new Document
        {
            UserId = userId,
            Title = request.Title,
            DocumentType = request.DocumentType,
            FileType = request.FileType,
            FileSizeBytes = request.FileSizeBytes,
            Version = existingCount + 1
        };

        _db.Documents.Add(doc);
        await _db.SaveChangesAsync();
        return MapToDto(doc);
    }

    public async Task<bool> SetDefaultDocumentAsync(Guid userId, Guid documentId)
    {
        var doc = await _db.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId && !d.IsDeleted);
        if (doc == null) return false;

        var existing = await _db.Documents.Where(d => d.UserId == userId && d.DocumentType == doc.DocumentType && d.IsDefault).ToListAsync();
        foreach (var e in existing) e.IsDefault = false;

        doc.IsDefault = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteDocumentAsync(Guid userId, Guid documentId)
    {
        var doc = await _db.Documents.FirstOrDefaultAsync(d => d.Id == documentId && d.UserId == userId && !d.IsDeleted);
        if (doc == null) return false;
        doc.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<CoverLetterTemplateDto>> GetCoverLetterTemplatesAsync(Guid userId)
    {
        return await _db.CoverLetterTemplates
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .OrderByDescending(c => c.UpdatedAt)
            .Select(c => new CoverLetterTemplateDto(c.Id, c.Title, c.Content, c.Language, c.IsDefault, c.CreatedAt, c.UpdatedAt))
            .ToListAsync();
    }

    public async Task<CoverLetterTemplateDto> CreateCoverLetterTemplateAsync(Guid userId, CreateCoverLetterTemplateRequest request)
    {
        var template = new CoverLetterTemplate
        {
            UserId = userId,
            Title = request.Title,
            Content = request.Content,
            Language = request.Language
        };
        _db.CoverLetterTemplates.Add(template);
        await _db.SaveChangesAsync();
        return new CoverLetterTemplateDto(template.Id, template.Title, template.Content, template.Language, template.IsDefault, template.CreatedAt, template.UpdatedAt);
    }

    public async Task<CoverLetterTemplateDto?> UpdateCoverLetterTemplateAsync(Guid userId, Guid id, UpdateCoverLetterTemplateRequest request)
    {
        var template = await _db.CoverLetterTemplates.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && !c.IsDeleted);
        if (template == null) return null;

        if (request.Title != null) template.Title = request.Title;
        if (request.Content != null) template.Content = request.Content;
        if (request.Language != null) template.Language = request.Language;
        template.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return new CoverLetterTemplateDto(template.Id, template.Title, template.Content, template.Language, template.IsDefault, template.CreatedAt, template.UpdatedAt);
    }

    public async Task<bool> DeleteCoverLetterTemplateAsync(Guid userId, Guid id)
    {
        var template = await _db.CoverLetterTemplates.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId && !c.IsDeleted);
        if (template == null) return false;
        template.IsDeleted = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<GeneratedCoverLetterDto>> GetGeneratedCoverLettersAsync(Guid userId)
    {
        return await _db.GeneratedCoverLetters
            .Where(g => g.UserId == userId && !g.IsDeleted)
            .OrderByDescending(g => g.CreatedAt)
            .Select(g => new GeneratedCoverLetterDto(g.Id, g.TemplateId, g.ApplicationId, g.Title, g.Content, g.Status, g.IsAiGenerated, g.CreatedAt, g.UpdatedAt))
            .ToListAsync();
    }

    public async Task<GeneratedCoverLetterDto> CreateGeneratedCoverLetterAsync(Guid userId, CreateGeneratedCoverLetterRequest request)
    {
        var letter = new GeneratedCoverLetter
        {
            UserId = userId,
            TemplateId = request.TemplateId,
            ApplicationId = request.ApplicationId,
            Title = request.Title,
            Content = request.Content,
            IsAiGenerated = request.IsAiGenerated
        };
        _db.GeneratedCoverLetters.Add(letter);
        await _db.SaveChangesAsync();
        return new GeneratedCoverLetterDto(letter.Id, letter.TemplateId, letter.ApplicationId, letter.Title, letter.Content, letter.Status, letter.IsAiGenerated, letter.CreatedAt, letter.UpdatedAt);
    }

    private static DocumentDto MapToDto(Document d) =>
        new(d.Id, d.Title, d.DocumentType, d.FileType, d.FileSizeBytes, d.IsDefault, d.Version, d.CreatedAt, d.UpdatedAt);
}
