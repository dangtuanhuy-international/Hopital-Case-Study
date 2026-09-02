using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Api.Controllers;

[ApiController, Authorize, Route("api/v1/files")]
public sealed class FilesController(IWebHostEnvironment environment) : ControllerBase
{
    private static readonly HashSet<string> AllowedTypes = ["image/jpeg", "image/png", "image/webp", "application/pdf", "text/plain"];
    private string Root => Path.Combine(environment.ContentRootPath, ".appdata", "uploads");

    [HttpPost, RequestSizeLimit(20 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file, [FromForm] string category = "attachment", [FromForm] Guid? ownerId = null, CancellationToken ct = default)
    {
        if (file.Length == 0 || file.Length > 20 * 1024 * 1024) return Problem(statusCode: 413, title: "Invalid file size");
        if (!AllowedTypes.Contains(file.ContentType)) return Problem(statusCode: 415, title: "Unsupported file type");
        Directory.CreateDirectory(Root);
        var id = Guid.NewGuid();
        var extension = Path.GetExtension(Path.GetFileName(file.FileName));
        await using var output = System.IO.File.Create(Path.Combine(Root, $"{id:N}{extension}"));
        await file.CopyToAsync(output, ct);
        return CreatedAtAction(nameof(Download), new { id }, new { id, fileName = Path.GetFileName(file.FileName), file.ContentType, file.Length, category, ownerId });
    }

    [HttpGet("{id:guid}")]
    public IActionResult Download(Guid id)
    {
        if (!Directory.Exists(Root)) return NotFound();
        var path = Directory.EnumerateFiles(Root, $"{id:N}.*").SingleOrDefault();
        return path is null ? NotFound() : PhysicalFile(path, "application/octet-stream", Path.GetFileName(path));
    }

    [HttpDelete("{id:guid}"), Authorize(Policy = "HospitalAdministrator")]
    public IActionResult Delete(Guid id)
    {
        if (!Directory.Exists(Root)) return NotFound();
        var path = Directory.EnumerateFiles(Root, $"{id:N}.*").SingleOrDefault();
        if (path is null) return NotFound();
        System.IO.File.Delete(path);
        return NoContent();
    }
}
