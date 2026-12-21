
using Claims.Api.Data;
using Claims.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RepairerMessagesController : ControllerBase
{
    private readonly ClaimsDbContext _db;

    public RepairerMessagesController(ClaimsDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RepairerMessage>>> GetMessages(
        [FromQuery] int? claimId)
    {
        var query = _db.RepairerMessages.AsQueryable();

        if (claimId.HasValue)
        {
            query = query.Where(m => m.ClaimId == claimId.Value);
        }

        var messages = await query
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        return Ok(messages);
    }

    [HttpPost]
    public async Task<ActionResult<RepairerMessage>> CreateMessage(
        RepairerMessage message)
    {
        var claim = await _db.Claims.FindAsync(message.ClaimId);

        if (claim == null)
            return BadRequest("The selected claim does not exist.");

        if (string.IsNullOrWhiteSpace(message.Message))
            return BadRequest("Message cannot be empty.");

        if (string.IsNullOrWhiteSpace(message.Subject))
            return BadRequest("Subject is required.");

        message.Id = 0;
        message.RepairerName = claim.RepairerName;
        message.Direction = "Outgoing";
        message.SentAt = DateTime.UtcNow;

        _db.RepairerMessages.Add(message);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetMessages),
            new { claimId = message.ClaimId },
            message);
    }
}
