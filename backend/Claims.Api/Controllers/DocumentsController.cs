
using Claims.Api.Data;
using Claims.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Claims.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly ClaimsDbContext _db;
    private readonly IWebHostEnvironment _environment;

    private const long MaxFileSize = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    {
        ".pdf", ".jpg", ".jpeg", ".png"
    };

    public DocumentsController(
        ClaimsDbContext db,
        IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Document>>> GetDocuments(
        [FromQuery] int? claimId)
    {
        var query = _db.Documents.AsQueryable();

        if (claimId.HasValue)
        {
            query = query.Where(d => d.ClaimId == claimId.Value);
        }

        var documents = await query
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync();

        return Ok(documents);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
   public async Task<ActionResult<Document>> UploadDocument(
    [FromForm] int claimId,
    IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please select a file.");

        if (file.Length > MaxFileSize)
            return BadRequest("Maximum file size is 10 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            return BadRequest("Only PDF, JPG and PNG files are allowed.");

        var claimExists = await _db.Claims.AnyAsync(c => c.Id == claimId);

        if (!claimExists)
            return BadRequest("The selected claim does not exist.");

        var uploadDirectory = Path.Combine(
            _environment.ContentRootPath,
            "uploads");

        Directory.CreateDirectory(uploadDirectory);

        var storedFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadDirectory, storedFileName);

        var document = new Document
        {
            ClaimId = claimId,
            FileName = Path.GetFileName(file.FileName),
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedAt = DateTime.UtcNow
        };

        try
        {
            await using (var stream = System.IO.File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }

            _db.Documents.Add(document);
            await _db.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetDocuments),
                new { claimId = document.ClaimId },
                document);
        }
        catch
        {
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            throw;
        }
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        var document = await _db.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "uploads",
            document.StoredFileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound("Document file not found.");

        return PhysicalFile(
            filePath,
            document.ContentType,
            document.FileName);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDocument(int id)
    {
        var document = await _db.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        var filePath = Path.Combine(
            _environment.ContentRootPath,
            "uploads",
            document.StoredFileName);

        _db.Documents.Remove(document);
        await _db.SaveChangesAsync();

        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

        return NoContent();
    }
}
