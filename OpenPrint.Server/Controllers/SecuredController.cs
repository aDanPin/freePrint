using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OpenPrint.Server.Controllers;

public abstract class SecuredController(OpenprintContext db) : ControllerBase
{
    protected readonly OpenprintContext Db = db;
    protected string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    protected async Task<bool> IsUserOwnerOfOrder(int orderId, CancellationToken ct) =>
        await Db.Orders.AnyAsync(o => o.Id == orderId && o.UserId == UserId, ct);

    protected async Task<bool> IsUserOwnerOfPrinter(int printerId, CancellationToken ct) =>
        await Db.Printers.AnyAsync(p => p.Id == printerId && p.OwnerId == UserId, ct);

    protected async Task<bool> IsUserOwnerOfPrinterOrOrder(int orderId, CancellationToken ct)
    {
        var order = await Db.Orders.FirstOrDefaultAsync(o => o.Id == orderId, ct);
        if (order == null) return false;
        if (order.UserId == UserId) return true;
        return await Db.Printers.AnyAsync(p => p.Id == order.PrinterId && p.OwnerId == UserId, ct);
    }
}
