using BewerbungsManager.DTOs.Documents;
using BewerbungsManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BewerbungsManager.Controllers;

[ApiController]
[Route("api/documents")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly DocumentService _documentService;

    public DocumentsController(DocumentService documentService) => _documentService = documentService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<DocumentDto>>> GetDocuments([FromQuery] string? type = null)
    {
        var docs = await _documentService.GetDocumentsAsync(UserId, type);
        return Ok(docs);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<DocumentDto>> UploadDocument(
        IFormFile file,
        [FromForm] string documentType = "CV")
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Keine Datei ausgewählt." });

        try
        {
            var doc = await _documentService.UploadDocumentAsync(UserId, file, documentType);
            return Created($"/api/documents/{doc.Id}", doc);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/set-default")]
    public async Task<IActionResult> SetDefault(Guid id)
    {
        var success = await _documentService.SetDefaultDocumentAsync(UserId, id);
        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDocument(Guid id)
    {
        var success = await _documentService.DeleteDocumentAsync(UserId, id);
        return success ? NoContent() : NotFound();
    }
}
