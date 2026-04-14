using BewerbungsManager.Data;
using BewerbungsManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BewerbungsManager.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly AppDbContext _db;

    public AiController(AppDbContext db) => _db = db;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("cv-analyze")]
    public async Task<IActionResult> AnalyzeCv([FromBody] CvAnalyzeRequest request)
    {
        _db.AiUsageLogs.Add(new AiUsageLog { UserId = UserId, Feature = "cv-analyze", TokensUsed = 0, Model = "stub", Success = true });
        await _db.SaveChangesAsync();

        return Ok(new
        {
            skills = new[] { "C#", ".NET", "REST API", "SQL", "Docker" },
            experience = "5 Jahre Berufserfahrung als Backend-Entwickler",
            strengths = new[] { "Sauberer Code", "Teamarbeit", "Problemlösung" },
            weaknesses = new[] { "Öffentliches Sprechen", "Frontend-Kenntnisse ausbaubar" },
            technologies = new[] { "ASP.NET Core", "Entity Framework", "PostgreSQL", "Angular" },
            education = "Bachelor of Science, Informatik",
            improvements = new[]
            {
                "Cloud-Kenntnisse (Azure/AWS) hinzufügen",
                "Mehr GitHub-Projekte verlinken",
                "Soft Skills konkreter belegen"
            }
        });
    }

    [HttpPost("job-match")]
    public async Task<IActionResult> JobMatch([FromBody] JobMatchRequest request)
    {
        _db.AiUsageLogs.Add(new AiUsageLog { UserId = UserId, Feature = "job-match", TokensUsed = 0, Model = "stub", Success = true });
        await _db.SaveChangesAsync();

        return Ok(new
        {
            matchScore = 78,
            missingKeywords = new[] { "Kubernetes", "Azure DevOps", "Microservices" },
            presentKeywords = new[] { "C#", ".NET", "PostgreSQL", "REST API" },
            cvImprovements = new[]
            {
                "Kubernetes-Erfahrung hervorheben oder aufbauen",
                "Azure DevOps-Kenntnisse erwähnen"
            },
            summary = "Gute Übereinstimmung. Einige technische Keywords fehlen."
        });
    }

    [HttpPost("generate-cover-letter")]
    public async Task<IActionResult> GenerateCoverLetter([FromBody] GenerateCoverLetterRequest request)
    {
        _db.AiUsageLogs.Add(new AiUsageLog { UserId = UserId, Feature = "cover-letter-generate", TokensUsed = 0, Model = "stub", Success = true });
        await _db.SaveChangesAsync();

        return Ok(new
        {
            content = $"Sehr geehrte Damen und Herren,\n\nmit großem Interesse habe ich Ihre Stellenausschreibung für die Position als {request.JobTitle} bei {request.Company} gelesen. Mit meiner Erfahrung in der Softwareentwicklung und meinen nachgewiesenen Kenntnissen bin ich überzeugt, einen wertvollen Beitrag zu Ihrem Team leisten zu können.\n\n[KI-generierter Entwurf - bitte überprüfen und anpassen]\n\nMit freundlichen Grüßen",
            warning = "Dies ist ein KI-generierter Entwurf. Bitte prüfen Sie den Inhalt sorgfältig und passen Sie ihn an Ihre persönliche Situation an.",
            isAiGenerated = true
        });
    }
}

public record CvAnalyzeRequest(Guid? DocumentId = null);
public record JobMatchRequest(string Company = "", string JobTitle = "", string? JobDescription = null, string? JobUrl = null);
public record GenerateCoverLetterRequest(string Company = "", string JobTitle = "", Guid? DocumentId = null, Guid? ApplicationId = null);
