using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OpenPrint.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/orders")]
public class OrdersController(OpenprintContext db) : ControllerBase
{
    [HttpPost]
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
            var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            Directory.CreateDirectory(uploads);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var fullPath = Path.Combine(uploads, fileName);
            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, ct);
            filePath = $"/uploads/{fileName}";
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
}
