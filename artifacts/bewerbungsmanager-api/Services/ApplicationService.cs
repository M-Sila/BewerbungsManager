using BewerbungsManager.Data;
using BewerbungsManager.DTOs.Applications;
using BewerbungsManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsManager.Services;

public class ApplicationService
{
    private readonly AppDbContext _db;

    public ApplicationService(AppDbContext db) => _db = db;

    public async Task<PagedResult<ApplicationDto>> GetApplicationsAsync(Guid userId, ApplicationListQuery query)
    {
        var q = _db.Applications
            .Include(a => a.Tags)
            .Include(a => a.Attachments)
            .Where(a => a.UserId == userId && !a.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(a => a.Status == query.Status);

        if (!string.IsNullOrWhiteSpace(query.Source))
            q = q.Where(a => a.Source == query.Source);

        if (query.Year.HasValue)
            q = q.Where(a => a.ApplicationDate.Year == query.Year.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.ToLower();
            q = q.Where(a => a.Company.ToLower().Contains(search) || a.JobTitle.ToLower().Contains(search));
        }

        var total = await q.CountAsync();
        var items = await q
            .OrderByDescending(a => a.ApplicationDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(a => MapToDto(a))
            .ToListAsync();

        return new PagedResult<ApplicationDto>(items, total, query.Page, query.PageSize, (int)Math.Ceiling((double)total / query.PageSize));
    }

    public async Task<ApplicationDetailDto?> GetApplicationByIdAsync(Guid userId, Guid id)
    {
        var app = await _db.Applications
            .Include(a => a.Tags)
            .Include(a => a.Attachments)
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId && !a.IsDeleted);

        return app == null ? null : MapToDetailDto(app);
    }

    public async Task<ApplicationDetailDto> CreateApplicationAsync(Guid userId, CreateApplicationRequest request)
    {
        var app = new Application
        {
            UserId = userId,
            Company = request.Company,
            JobTitle = request.JobTitle,
            Source = request.Source,
            Status = request.Status,
            ApplicationDate = request.ApplicationDate ?? DateTime.UtcNow,
            Location = request.Location,
            JobUrl = request.JobUrl,
            JobDescription = request.JobDescription,
            Notes = request.Notes,
            ContactPerson = request.ContactPerson,
            ContactEmail = request.ContactEmail
        };

        if (request.Tags != null)
            app.Tags = request.Tags.Select(t => new ApplicationTag { Tag = t }).ToList();

        _db.Applications.Add(app);
        await _db.SaveChangesAsync();

        return MapToDetailDto(app);
    }

    public async Task<ApplicationDetailDto?> UpdateApplicationAsync(Guid userId, Guid id, UpdateApplicationRequest request)
    {
        var app = await _db.Applications.Include(a => a.Tags).Include(a => a.Attachments).FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId && !a.IsDeleted);
        if (app == null) return null;

        if (request.Company != null) app.Company = request.Company;
        if (request.JobTitle != null) app.JobTitle = request.JobTitle;
        if (request.Source != null) app.Source = request.Source;
        if (request.Status != null) app.Status = request.Status;
        if (request.ApplicationDate.HasValue) app.ApplicationDate = request.ApplicationDate.Value;
        if (request.Location != null) app.Location = request.Location;
        if (request.JobUrl != null) app.JobUrl = request.JobUrl;
        if (request.JobDescription != null) app.JobDescription = request.JobDescription;
        if (request.Notes != null) app.Notes = request.Notes;
        if (request.ContactPerson != null) app.ContactPerson = request.ContactPerson;
        if (request.ContactEmail != null) app.ContactEmail = request.ContactEmail;

        if (request.Tags != null)
        {
            _db.ApplicationTags.RemoveRange(app.Tags);
            app.Tags = request.Tags.Select(t => new ApplicationTag { Tag = t, ApplicationId = app.Id }).ToList();
        }

        app.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return MapToDetailDto(app);
    }

    public async Task<bool> DeleteApplicationAsync(Guid userId, Guid id)
    {
        var app = await _db.Applications.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId && !a.IsDeleted);
        if (app == null) return false;

        app.IsDeleted = true;
        app.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    private static ApplicationDto MapToDto(Application a) =>
        new(a.Id, a.Company, a.JobTitle, a.Source, a.Status, a.ApplicationDate,
            a.Location, a.JobUrl, a.JobDescription, a.Notes, a.ContactPerson, a.ContactEmail,
            a.Tags.Select(t => t.Tag).ToList(), a.Attachments.Count, a.CreatedAt, a.UpdatedAt);

    private static ApplicationDetailDto MapToDetailDto(Application a) =>
        new(a.Id, a.Company, a.JobTitle, a.Source, a.Status, a.ApplicationDate,
            a.Location, a.JobUrl, a.JobDescription, a.Notes, a.ContactPerson, a.ContactEmail,
            a.Tags.Select(t => t.Tag).ToList(),
            a.Attachments.Select(att => new AttachmentDto(att.Id, att.FileName, att.FileType, att.FileSizeBytes, att.CreatedAt)).ToList(),
            a.CreatedAt, a.UpdatedAt);
}
