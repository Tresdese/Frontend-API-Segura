using System.Security.Claims;
using frontendnet.Models;
using frontendnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace frontendnet;

[Authorize]
public class PerfilController(PerfilClientService perfil) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.TimeRemaining = await perfil.ObtenTiempoAsync();
        return View(new AuthUser { Email = User.Identity?.Name ?? "", Nombre = User.FindFirstValue(ClaimTypes.GivenName) ?? "", Rol = User.FindFirstValue(ClaimTypes.Role) ?? "" });
    }
}
