using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace OpenPrint.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/my/orders")]
public class MyOrdersController(OpenprintContext db) : SecuredController(db)
{
    [HttpGet("getmine")]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        return Ok(await Db.Orders
            .Where(o => o.UserId == UserId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new { o.Id, o.Description, o.Filetoprint, o.Status, o.PrinterId, Created = o.CreatedAt.ToString("g") })
            .ToListAsync(ct));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!await IsUserOwnerOfOrder(id, ct)) return Forbid();
        
        var order = await Db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == UserId, ct);
        if (order == null) return NotFound();

        Db.Orders.Remove(order);
        await Db.SaveChangesAsync(ct);
        return Ok();
    }
}
