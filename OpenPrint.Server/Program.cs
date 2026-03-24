using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using OpenPrint.Server;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT");
if (port != null)
    builder.WebHost.UseUrls($"http://+:{port}");

builder.Services.AddOutputCache();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<OpenprintContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("OpenPrintDB"),
        o => o.UseNetTopologySuite()
    ));

builder.Services
    .AddAuth0WebAppAuthentication(o =>
    {
        o.Domain = builder.Configuration["Auth0:Domain"]!;
        o.ClientId = builder.Configuration["Auth0:ClientId"]!;
        o.ClientSecret = builder.Configuration["Auth0:ClientSecret"];
        o.CallbackPath = "/callback";
    });

builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});

var app = builder.Build();

var forwardedHeadersOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor 
        | ForwardedHeaders.XForwardedProto 
        | ForwardedHeaders.XForwardedHost
};
forwardedHeadersOptions.KnownNetworks.Clear();
forwardedHeadersOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeadersOptions);

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseOutputCache();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseFileServer();

app.MapFallbackToFile("index.html");

app.Run();
