using System.Security.Claims;
using frontendnet.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace frontendnet.Services;

public class AuthClientService(HttpClient client, IHttpContextAccessor accessor)
{
    public async Task<AuthUser> ObtenTokenAsync(string email, string password)
    {
        using var response = await client.PostAsJsonAsync("api/auth", new Login { Email = email, Password = password });
        response.EnsureSuccessStatusCode();
        var user = await response.Content.ReadFromJsonAsync<AuthUser>();
        if (user is null || string.IsNullOrWhiteSpace(user.Jwt) || string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.Rol))
            throw new InvalidOperationException("Respuesta de autenticación inválida.");
        return user;
    }

    public async Task IniciaSesionAsync(IEnumerable<Claim> claims)
    {
        var context = accessor.HttpContext ?? throw new InvalidOperationException();
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        context.User = principal;
    }
}
