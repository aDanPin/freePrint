using System.Security.Claims;
using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace OpenPrint.Server.Controllers;

[Route("api/auth")]
public class AuthController : ControllerBase
{
    [HttpGet("login")]
    public IActionResult Login(string returnUrl = "/")
    {
        if (!Url.IsLocalUrl(returnUrl)) returnUrl = "/";
        return Challenge(
            new AuthenticationProperties { RedirectUri = returnUrl },
            Auth0Constants.AuthenticationScheme);
    }

    [HttpGet("logout")]
    public async Task Logout()
    {
        await HttpContext.SignOutAsync(Auth0Constants.AuthenticationScheme,
            new AuthenticationProperties { RedirectUri = "/" });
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
            name = User.Identity.Name,
            id = User.FindFirstValue(ClaimTypes.NameIdentifier)
        });
    }
}
