using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OpenPrint.Server.Controllers;

[ApiController]
[Route("api/printers")]
public class PrintersController(OpenprintContext db) : SecuredController(db)
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var printers = await Db.Printers.Take(50).ToListAsync(ct);
        return Ok(printers.Select(p => new
        {
            p.Id, p.Name, p.Description, p.Status,
            Lat = p.Location.Y, Lng = p.Location.X, p.CreatedAt
        }));
    }
}
