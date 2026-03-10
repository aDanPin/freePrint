using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OpenPrint.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/my/orders")]
public class MyOrdersController(OpenprintContext db) : ControllerBase
{
    string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("getmine")]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        return Ok(await db.Orders
            .Where(o => o.UserId == UserId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new { o.Id, o.Description, o.Filetoprint, o.Status, o.PrinterId, Created = o.CreatedAt.ToString("g") })
            .ToListAsync(ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId, ct);
        if (order == null) return NotFound();

        db.Orders.Remove(order);
        await db.SaveChangesAsync(ct);
        return Ok();
    }
}
