using Microsoft.AspNetCore.Mvc;

namespace frontendnet;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Error() => View();
    public IActionResult AccessDenied() => View();
}
