using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
using OpenPrint.Server;

var builder = WebApplication.CreateBuilder(args);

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

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (app.Environment.IsProduction())  {
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

app.UseExceptionHandler();

app.UseOutputCache();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.UseFileServer();
var provider = new FileExtensionContentTypeProvider();
provider.Mappings[".stl"]   = "model/stl";
provider.Mappings[".3mf"]   = "model/3mf";
provider.Mappings[".obj"]   = "model/obj";
provider.Mappings[".gcode"] = "text/x-gcode";
provider.Mappings[".step"]  = "model/step";
provider.Mappings[".stp"]   = "model/step";
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads")),
    RequestPath = "/uploads",
    ContentTypeProvider = provider
});

app.MapFallbackToFile("index.html");

app.Run();
