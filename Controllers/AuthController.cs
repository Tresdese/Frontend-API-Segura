using System.Security.Claims;
using frontendnet.Models;
using frontendnet.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace frontendnet;

public class AuthController(AuthClientService auth) : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Index() => View(new Login());

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Index(Login model)
    {
        if (!ModelState.IsValid) return View(model);
        try
        {
            var token = await auth.ObtenTokenAsync(model.Email, model.Password);
            await auth.IniciaSesionAsync(new Claim[]
            {
                new(ClaimTypes.Name, token.Email),
                new(ClaimTypes.GivenName, token.Nombre),
                new(ClaimTypes.Role, token.Rol),
                new("jwt", token.Jwt)
            });
            return RedirectToAction("Index", token.Rol == "Administrador" ? "Productos" : "Home");
        }
        catch (HttpRequestException ex) when (ex.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.BadRequest or System.Net.HttpStatusCode.Forbidden)
        {
            ModelState.AddModelError("", "Credenciales no válidas.");
        }
        catch (Exception)
        {
            ModelState.AddModelError("", "No fue posible iniciar sesión. Verifica el backend.");
        }
        return View(model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Index));
    }
}
