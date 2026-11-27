using frontendnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace frontendnet;

[Authorize(Roles = "Usuario,Administrador")]
public class ComprarController(ProductosClientService productos, IConfiguration configuration) : Controller
{
    public async Task<IActionResult> Index(string? s)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        ViewBag.Search = s;
        return View(await productos.GetAsync(s));
    }
}
