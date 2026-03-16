using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Microsoft.AspNetCore.Authorization;

namespace OpenPrint.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/my/printers")]
public class MyPrintersController(OpenprintContext db) : SecuredController(db)
{

    [HttpGet("getmine")]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        var printers = await Db.Printers.Where(p => p.OwnerId == UserId).ToListAsync(ct);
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
        Db.Printers.Add(printer);
        await Db.SaveChangesAsync(ct);
        return Created($"/api/my/printers/{printer.Id}", new { printer.Id });
    }

    [HttpGet("{id:int}/orders")]
    public async Task<IActionResult> GetOrders(int id, CancellationToken ct)
    {
        if (!await IsUserOwnerOfPrinter(id, ct)) return Forbid();

        return Ok(await Db.Orders
            .Where(o => o.PrinterId == id)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new { o.Id, o.Description, o.Filetoprint, o.Status, Created = o.CreatedAt.ToString("g") })
            .ToListAsync(ct));
    }

    [HttpPut("orders/{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, CancellationToken ct)
    {
        if (!await IsUserOwnerOfPrinterOrOrder(id, ct)) return Forbid();

        var form = await Request.ReadFormAsync(ct);
        short.TryParse(form["status"], out var status);

        var order = await Db.Orders.FindAsync(new object[] { id }, ct);
        if (order == null) return NotFound();

        order.Status = status;
        await Db.SaveChangesAsync(ct);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!await IsUserOwnerOfPrinter(id, ct)) return Forbid();

        var printer = await Db.Printers.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == UserId, ct);
        if (printer == null) return NotFound();

        Db.Printers.Remove(printer);
        await Db.SaveChangesAsync(ct);
        return Ok();
    }
}
