using BewerbungsManager.Data;
using BewerbungsManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BewerbungsManager.Controllers;

[ApiController]
[Route("api/integrations")]
[Authorize]
public class IntegrationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public IntegrationsController(AppDbContext db) => _db = db;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var accounts = await _db.IntegrationAccounts
            .Where(i => i.UserId == UserId)
            .Select(i => new { i.Id, i.Provider, i.Email, i.IsConnected, i.ConsentGiven, i.LastSyncAt })
            .ToListAsync();

        var providers = new[] { "Outlook", "Gmail" };
        var result = providers.Select(p =>
        {
            var acc = accounts.FirstOrDefault(a => a.Provider == p);
            return new
            {
                Provider = p,
                IsConnected = acc?.IsConnected ?? false,
                Email = acc?.Email,
                ConsentGiven = acc?.ConsentGiven ?? false,
                LastSyncAt = acc?.LastSyncAt
            };
        }).ToList();

        return Ok(result);
    }

    [HttpPost("{provider}/sync")]
    public async Task<IActionResult> TriggerSync(string provider)
    {
        var account = await _db.IntegrationAccounts.FirstOrDefaultAsync(i => i.UserId == UserId && i.Provider == provider);

        if (account == null || !account.IsConnected)
            return BadRequest(new { message = $"{provider} is not connected. This feature is prepared for future integration." });

        var log = new IntegrationSyncLog
        {
            IntegrationAccountId = account.Id,
            Status = "Completed",
            EmailsScanned = 0,
            SuggestionsFound = 0
        };
        _db.IntegrationSyncLogs.Add(log);
        account.LastSyncAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Sync triggered (stub). No real emails were processed.", status = "Completed" });
    }

    [HttpGet("{provider}/sync-logs")]
    public async Task<IActionResult> GetSyncLogs(string provider)
    {
        var account = await _db.IntegrationAccounts.FirstOrDefaultAsync(i => i.UserId == UserId && i.Provider == provider);
        if (account == null) return Ok(new List<object>());

        var logs = await _db.IntegrationSyncLogs
            .Where(l => l.IntegrationAccountId == account.Id)
            .OrderByDescending(l => l.CreatedAt)
            .Take(20)
            .Select(l => new { l.Id, l.Status, l.EmailsScanned, l.SuggestionsFound, l.CreatedAt })
            .ToListAsync();

        return Ok(logs);
    }
}
