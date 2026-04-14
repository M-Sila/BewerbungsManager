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

    public CoverLettersController(DocumentService documentService) => _documentService = documentService;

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
