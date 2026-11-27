using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace frontendnet;

[Authorize(Roles = "Usuario,Administrador")]
public class CarritoController : Controller
{
    public IActionResult Index() => View();
}
