using System.Security.Claims;
using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OpenPrint.Server.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpGet("login")]
    public async Task Login(string? returnUrl)
    {
        var props = new LoginAuthenticationPropertiesBuilder()
            .WithRedirectUri(returnUrl ?? "/")
            .Build();
        await HttpContext.ChallengeAsync(Auth0Constants.AuthenticationScheme, props);
    }

    [Authorize]
    [HttpGet("logout")]
    public async Task Logout()
    {
        var props = new LogoutAuthenticationPropertiesBuilder()
            .WithRedirectUri("/")
            .Build();
        await HttpContext.SignOutAsync(Auth0Constants.AuthenticationScheme, props);
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        if (User.Identity?.IsAuthenticated != true)
            return Ok(new { authenticated = false });

        return Ok(new
        {
            authenticated = true,
            name = User.Identity.Name ?? User.FindFirstValue(ClaimTypes.NameIdentifier),
            id = User.FindFirstValue(ClaimTypes.NameIdentifier)
        });
    }
}
