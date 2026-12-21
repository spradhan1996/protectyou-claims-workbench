using Claims.Api.Data;
using Claims.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimsController : ControllerBase
{
    private readonly ClaimsDbContext _db;

    public ClaimsController(ClaimsDbContext db)
    {
        _db = db;
    }

    // GET: api/claims
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Claim>>> GetClaims(
        [FromQuery] string? search,
        [FromQuery] string? status)
    {
        var query = _db.Claims.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c =>
                c.ClaimNumber.Contains(search) ||
                c.PolicyholderName.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var claims = await query
            .OrderByDescending(c => c.DateSubmitted)
            .ToListAsync();

        return Ok(claims);
    }

    // GET: api/claims/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Claim>> GetClaim(int id)
    {
        var claim = await _db.Claims.FindAsync(id);

        if (claim == null)
            return NotFound();

        return Ok(claim);
    }

    // POST: api/claims
    [HttpPost]
    public async Task<ActionResult<Claim>> CreateClaim(Claim claim)
    {
        claim.Id = 0;

        if (string.IsNullOrWhiteSpace(claim.ClaimNumber) ||
            string.IsNullOrWhiteSpace(claim.PolicyholderName))
        {
            return BadRequest("Claim number and policyholder name are required.");
        }

        var duplicate = await _db.Claims.AnyAsync(
            c => c.ClaimNumber == claim.ClaimNumber);

        if (duplicate)
            return Conflict("A claim with this claim number already exists.");

        _db.Claims.Add(claim);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetClaim),
            new { id = claim.Id },
            claim);
    }

    // PUT: api/claims/1/status
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateClaimStatusRequest request)
    {
        var claim = await _db.Claims.FindAsync(id);

        if (claim == null)
            return NotFound();

        var validStatuses = new[]
        {
            "Pending Review",
            "In Progress",
            "Resolved",
            "Rejected"
        };

        if (!validStatuses.Contains(request.Status))
            return BadRequest("Invalid claim status.");

        claim.Status = request.Status;

        await _db.SaveChangesAsync();

        return Ok(claim);
    }
}

public class UpdateClaimStatusRequest
{
    public string Status { get; set; } = string.Empty;
}