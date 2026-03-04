using Auth0.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using OpenPrint.Server;


var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRedisClientBuilder("cache").WithOutputCache();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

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

app.MapControllers();
app.MapDefaultEndpoints();
app.UseFileServer();

app.Run();
