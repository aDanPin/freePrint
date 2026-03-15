using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;

namespace OpenPrint.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/orders")]
public class OrdersController(OpenprintContext db, IWebHostEnvironment env) : ControllerBase
{
    static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".stl", ".3mf", ".obj", ".gcode", ".step", ".stp" };

    const long MaxFileSize = 50 * 1024 * 1024; // 50 MB

    static string UploadsDir(IWebHostEnvironment env) =>
        Path.Combine(env.ContentRootPath, "uploads");

    [HttpPost]
    [RequestSizeLimit(MaxFileSize)]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var form = await Request.ReadFormAsync(ct);
        var printerId = short.Parse(form["printerId"]!);
        var description = form["description"].ToString();
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

        string? filePath = null;
        var file = form.Files.GetFile("file");
        if (file is { Length: > 0 })
        {
            var ext = Path.GetExtension(file.FileName);
            if (!AllowedExtensions.Contains(ext))
                return BadRequest("File type not allowed.");

            if (file.Length > MaxFileSize)
                return BadRequest("File too large.");

            var uploads = UploadsDir(env);
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploads, fileName);
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, ct);
            filePath = $"/api/orders/files/{fileName}";
        }

        var order = new Order
        {
            UserId = userId,
            PrinterId = printerId,
            Description = description,
            Filetoprint = filePath,
            Status = 0
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
        return Created($"/api/orders/{order.Id}", new { order.Id });
    }

    [HttpGet("files/{fileName}")]
    public async Task<IActionResult> GetFile(string fileName, CancellationToken ct)
    {
        var safe = Path.GetFileName(fileName);
        var filePath = $"/api/orders/files/{safe}";
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var order = await db.Orders.FirstOrDefaultAsync(o => o.Filetoprint == filePath, ct);
        if (order is null)
            return NotFound();

        var printer = await db.Printers.FirstOrDefaultAsync(p => p.Id == order.PrinterId, ct);
        if (printer is null)
            return NotFound();



        if (currentUserId != order.UserId && currentUserId != printer?.OwnerId)
            return Forbid();

        var path = Path.Combine(UploadsDir(env), safe);
        if (!System.IO.File.Exists(path))
            return NotFound();

        var provider = new FileExtensionContentTypeProvider();
        provider.TryGetContentType(safe, out var contentType);
        return PhysicalFile(path, contentType ?? "application/octet-stream");
    }
}
