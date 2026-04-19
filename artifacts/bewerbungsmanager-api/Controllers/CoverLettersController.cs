using BewerbungsManager.DTOs.Documents;
using BewerbungsManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BewerbungsManager.Controllers;

[ApiController]
[Route("api/cover-letters")]
[Authorize]
public class CoverLettersController : ControllerBase
{
    private readonly DocumentService _documentService;
    private readonly OpenAiService _openAiService;

    public CoverLettersController(DocumentService documentService, OpenAiService openAiService)
    {
        _documentService = documentService;
        _openAiService = openAiService;
    }

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("templates")]
    public async Task<ActionResult<List<CoverLetterTemplateDto>>> GetTemplates()
    {
        var templates = await _documentService.GetCoverLetterTemplatesAsync(UserId);
        return Ok(templates);
    }

    [HttpPost("templates")]
    public async Task<ActionResult<CoverLetterTemplateDto>> CreateTemplate([FromBody] CreateCoverLetterTemplateRequest request)
    {
        var template = await _documentService.CreateCoverLetterTemplateAsync(UserId, request);
        return Created($"/api/cover-letters/templates/{template.Id}", template);
    }

    [HttpPut("templates/{id}")]
    public async Task<ActionResult<CoverLetterTemplateDto>> UpdateTemplate(Guid id, [FromBody] UpdateCoverLetterTemplateRequest request)
    {
        var template = await _documentService.UpdateCoverLetterTemplateAsync(UserId, id, request);
        return template == null ? NotFound() : Ok(template);
    }

    [HttpDelete("templates/{id}")]
    public async Task<IActionResult> DeleteTemplate(Guid id)
    {
        var success = await _documentService.DeleteCoverLetterTemplateAsync(UserId, id);
        return success ? NoContent() : NotFound();
    }

    [HttpPost("templates/{id}/analyze")]
    public async Task<IActionResult> AnalyzeTemplate(Guid id)
    {
        var templates = await _documentService.GetCoverLetterTemplatesAsync(UserId);
        var template = templates.FirstOrDefault(t => t.Id == id);
        if (template == null) return NotFound();

        var result = await _openAiService.AnalyzeCoverLetterAsync(UserId, template.Content);
        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new
        {
            analysis = result.Text,
            tokensUsed = result.TokensUsed,
            model = result.Model,
            isAiGenerated = true,
            warning = "Dies ist eine KI-Analyse. Bitte bewerte das Feedback kritisch."
        });
    }

    [HttpPost("templates/{id}/improve")]
    public async Task<IActionResult> ImproveTemplate(Guid id)
    {
        var templates = await _documentService.GetCoverLetterTemplatesAsync(UserId);
        var template = templates.FirstOrDefault(t => t.Id == id);
        if (template == null) return NotFound();

        var result = await _openAiService.ImproveCoverLetterAsync(UserId, template.Content);
        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new
        {
            improvedContent = result.Text,
            tokensUsed = result.TokensUsed,
            model = result.Model,
            isAiGenerated = true,
            warning = "Dies ist ein KI-Vorschlag. Bitte prüfen und anpassen."
        });
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeText([FromBody] AiAnalyzeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest(new { message = "Inhalt ist erforderlich." });

        var result = await _openAiService.AnalyzeCoverLetterAsync(UserId, request.Content);
        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new
        {
            analysis = result.Text,
            tokensUsed = result.TokensUsed,
            model = result.Model,
            isAiGenerated = true,
            warning = "Dies ist eine KI-Analyse. Bitte bewerte das Feedback kritisch."
        });
    }

    [HttpPost("improve")]
    public async Task<IActionResult> ImproveText([FromBody] AiImproveRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
            return BadRequest(new { message = "Inhalt ist erforderlich." });

        var result = await _openAiService.ImproveCoverLetterAsync(UserId, request.Content);
        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new
        {
            improvedContent = result.Text,
            tokensUsed = result.TokensUsed,
            model = result.Model,
            isAiGenerated = true,
            warning = "Dies ist ein KI-Vorschlag. Bitte prüfen und anpassen."
        });
    }

    [HttpPost("generate")]
    public async Task<IActionResult> GenerateCoverLetter([FromBody] AiGenerateRequest request)
    {
        string? cvText = null;
        if (request.DocumentId.HasValue)
            cvText = await _documentService.GetExtractedTextAsync(UserId, request.DocumentId.Value);

        var result = await _openAiService.GenerateCoverLetterAsync(UserId, cvText, request.JobInfo);
        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new
        {
            content = result.Text,
            tokensUsed = result.TokensUsed,
            model = result.Model,
            isAiGenerated = true,
            warning = "Dies ist ein KI-generierter Entwurf. Bitte alle Platzhalter ersetzen und anpassen."
        });
    }

    [HttpGet("generated")]
    public async Task<ActionResult<List<GeneratedCoverLetterDto>>> GetGeneratedLetters()
    {
        var letters = await _documentService.GetGeneratedCoverLettersAsync(UserId);
        return Ok(letters);
    }

    [HttpPost("generated")]
    public async Task<ActionResult<GeneratedCoverLetterDto>> CreateGeneratedLetter([FromBody] CreateGeneratedCoverLetterRequest request)
    {
        var letter = await _documentService.CreateGeneratedCoverLetterAsync(UserId, request);
        return Created($"/api/cover-letters/generated/{letter.Id}", letter);
    }
}
