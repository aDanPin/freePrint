using System.Security.Claims;
using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using OpenPrint.Server.Data;
using OpenPrint.Server.Models;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRedisClientBuilder("cache").WithOutputCache();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<PrintersContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("OpenPrintDB"),
        o => o.UseNetTopologySuite()
    ));

builder.Services.Configure<CookiePolicyOptions>(o => o.MinimumSameSitePolicy = SameSiteMode.None);
builder.Services
    .AddAuth0WebAppAuthentication(o =>
    {
        o.Domain = builder.Configuration["Auth0:Domain"]!;
        o.ClientId = builder.Configuration["Auth0:ClientId"]!;
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) app.MapOpenApi();

app.UseOutputCache();
app.UseAuthentication();
app.UseAuthorization();

// ── API ────────────────────────────────────────────────
var api = app.MapGroup("/api");

// --- Printers (public) ---
api.MapGet("/printers", async (PrintersContext db, CancellationToken ct) =>
{
    var printers = await db.Printers.Take(50).ToListAsync(ct);
    return printers.Select(p => new
    {
        p.Id,
        p.Name,
        p.Description,
        p.Status,
        Lat = p.Location.Y,
        Lng = p.Location.X,
        p.CreatedAt
    });
});

// --- Orders (public create) ---
api.MapPost("/orders", async (HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var form = await http.Request.ReadFormAsync(ct);
    var printerId = short.Parse(form["printerId"]!);
    var description = form["description"].ToString();
    var userId = http.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";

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
        FileToPrint = filePath,
        Status = 0
    };
    db.Orders.Add(order);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/api/orders/{order.Id}", new { order.Id });
});

// --- My Printers (auth required) ---
var myPrinters = api.MapGroup("/my/printers").RequireAuthorization();

myPrinters.MapGet("/", async (HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var userId = http.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var printers = await db.Printers.Where(p => p.OwnerId == userId).ToListAsync(ct);
    return printers.Select(p => new
    {
        p.Id, p.Name, p.Description, p.Status,
        Lat = p.Location.Y, Lng = p.Location.X, p.CreatedAt
    });
});

myPrinters.MapPost("/", async (HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var form = await http.Request.ReadFormAsync(ct);
    var name = form["name"].ToString();
    var description = form["description"].ToString();
    double.TryParse(form["lat"], out var lat);
    double.TryParse(form["lng"], out var lng);
    var userId = http.User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    var printer = new Printer
    {
        Name = name,
        Description = description,
        Status = 0,
        Location = new Point(lng, lat) { SRID = 4326 },
        OwnerId = userId
    };
    db.Printers.Add(printer);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/api/my/printers/{printer.Id}", new { printer.Id });
});

myPrinters.MapGet("/{id:int}/orders", async (int id, PrintersContext db, CancellationToken ct) =>
{
    return await db.Orders
        .Where(o => o.PrinterId == id)
        .OrderByDescending(o => o.CreatedAt)
        .Select(o => new { o.Id, o.Description, o.Status, Created = o.CreatedAt.ToString("g") })
        .ToListAsync(ct);
});

myPrinters.MapPut("/orders/{id:int}/status", async (int id, HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var form = await http.Request.ReadFormAsync(ct);
    short.TryParse(form["status"], out var status);

    var order = await db.Orders.FindAsync(new object[] { id }, ct);
    if (order == null) return Results.NotFound();

    order.Status = status;
    await db.SaveChangesAsync(ct);
    return Results.Ok();
});

myPrinters.MapDelete("/{id:int}", async (int id, HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var userId = http.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var printer = await db.Printers.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == userId, ct);
    if (printer == null) return Results.NotFound();

    db.Printers.Remove(printer);
    await db.SaveChangesAsync(ct);
    return Results.Ok();
});

// --- My Orders (auth required) ---
var myOrders = api.MapGroup("/my/orders").RequireAuthorization();

myOrders.MapGet("/", async (HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var userId = http.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    return await db.Orders
        .Where(o => o.UserId == userId)
        .OrderByDescending(o => o.CreatedAt)
        .Select(o => new { o.Id, o.Description, o.FileToPrint, o.Status, o.PrinterId, Created = o.CreatedAt.ToString("g") })
        .ToListAsync(ct);
});

myOrders.MapDelete("/{id:int}", async (int id, HttpContext http, PrintersContext db, CancellationToken ct) =>
{
    var userId = http.User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId, ct);
    if (order == null) return Results.NotFound();

    db.Orders.Remove(order);
    await db.SaveChangesAsync(ct);
    return Results.Ok();
});

// --- Auth endpoints ---
api.MapGet("/auth/login", async (HttpContext http, string? returnUrl) =>
{
    var props = new LoginAuthenticationPropertiesBuilder()
        .WithRedirectUri(returnUrl ?? "/")
        .Build();
    await http.ChallengeAsync(Auth0Constants.AuthenticationScheme, props);
});

api.MapGet("/auth/logout", async (HttpContext http) =>
{
    var props = new LogoutAuthenticationPropertiesBuilder()
        .WithRedirectUri("/")
        .Build();
    await http.SignOutAsync(Auth0Constants.AuthenticationScheme, props);
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}).RequireAuthorization();

api.MapGet("/auth/me", (HttpContext http) =>
{
    if (http.User.Identity?.IsAuthenticated != true)
        return Results.Json(new { authenticated = false });

    return Results.Json(new
    {
        authenticated = true,
        name = http.User.Identity.Name ?? http.User.FindFirstValue(ClaimTypes.NameIdentifier),
        id = http.User.FindFirstValue(ClaimTypes.NameIdentifier)
    });
});

app.MapDefaultEndpoints();
app.UseFileServer();

app.Run();
