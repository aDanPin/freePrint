using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace OpenPrint.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/my/printers")]
public class MyPrintersController(PrintersContext db) : ControllerBase
{
    string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        return Ok();
        var printers = await db.Printers.Where(p => p.OwnerId == UserId).ToListAsync(ct);
        return Ok(printers.Select(p => new
        {
            p.Id, p.Name, p.Description, p.Status,
            Lat = p.Location.Y, Lng = p.Location.X, p.CreatedAt
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var form = await Request.ReadFormAsync(ct);
        var name = form["name"].ToString();
        var description = form["description"].ToString();
        double.TryParse(form["lat"], out var lat);
        double.TryParse(form["lng"], out var lng);

        var printer = new Printer
        {
            Name = name,
            Description = description,
            Status = 0,
            Location = new Point(lng, lat) { SRID = 4326 },
            OwnerId = UserId
        };
        db.Printers.Add(printer);
        await db.SaveChangesAsync(ct);
        return Created($"/api/my/printers/{printer.Id}", new { printer.Id });
    }

    [HttpGet("{id:int}/orders")]
    public async Task<IActionResult> GetOrders(int id, CancellationToken ct)
    {
        return Ok(await db.Orders
            .Where(o => o.PrinterId == id)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new { o.Id, o.Description, o.Status, Created = o.CreatedAt.ToString("g") })
            .ToListAsync(ct));
    }

    [HttpPut("orders/{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, CancellationToken ct)
    {
        var form = await Request.ReadFormAsync(ct);
        short.TryParse(form["status"], out var status);

        var order = await db.Orders.FindAsync(new object[] { id }, ct);
        if (order == null) return NotFound();

        order.Status = status;
        await db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        return Ok();
        /*
        var printer = await db.Printers.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == UserId, ct);
        if (printer == null) return NotFound();

        db.Printers.Remove(printer);
        await db.SaveChangesAsync(ct);
        return Ok();
    */
    }
}
