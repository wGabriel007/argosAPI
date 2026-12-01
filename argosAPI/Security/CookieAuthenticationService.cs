using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace argosAPI.Security;

public sealed class CookieAuthenticationService(IHttpContextAccessor httpContextAccessor)
{
    public async Task SignInAsync(
        int userId,
        string name,
        string email,
        int profile)
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "Não foi possível acessar o contexto HTTP atual.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, profile.ToString())
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));
    }

    public async Task SignOutAsync()
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "Não foi possível acessar o contexto HTTP atual.");

        await httpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
