using frontendnet.Models;
using frontendnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace frontendnet;

[Authorize(Roles = "Administrador")]
public class UsuariosController(UsuariosClientService service, RolesClientService roles) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await service.GetAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(string id)
    {
        var item = await service.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await OpcionesAsync();
        return View(new UsuarioPwd());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(UsuarioPwd item)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.PostAsync(item);
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex) when (ex.StatusCode != System.Net.HttpStatusCode.Unauthorized)
            {
                ModelState.AddModelError("", $"No fue posible guardar. API: {(int?)ex.StatusCode}.");
            }
        }
        await OpcionesAsync();
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(string id)
    {
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();
        await OpcionesAsync(item.Rol);
        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> Editar([FromRoute] string id, Usuario item)
    {
        if (id != item.Email) return BadRequest();
        if (string.Equals(User.Identity?.Name, id, StringComparison.OrdinalIgnoreCase))
        {
            var current = await service.GetAsync(id);
            if (current is null || current.Rol != item.Rol) return Forbid();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await service.PutAsync(item);
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex) when (ex.StatusCode != System.Net.HttpStatusCode.Unauthorized)
            {
                ModelState.AddModelError("", $"No fue posible guardar. API: {(int?)ex.StatusCode}.");
            }
        }
        await OpcionesAsync(item.Rol);
        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(string id)
    {
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();
        if (string.Equals(User.Identity?.Name, id, StringComparison.OrdinalIgnoreCase)) return Forbid();

        return View(item);
    }

    [HttpPost, ActionName("Eliminar")]
    public async Task<IActionResult> EliminarConfirmado(string id)
    {
        if (string.Equals(User.Identity?.Name, id, StringComparison.OrdinalIgnoreCase)) return Forbid();
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();

        try
        {
            await service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException ex) when (ex.StatusCode != System.Net.HttpStatusCode.Unauthorized)
        {
            ModelState.AddModelError("", $"No fue posible eliminar. API: {(int?)ex.StatusCode}.");

            return View("Eliminar", item);
        }
    }

    private async Task OpcionesAsync(object? selected = null)
    {
        ViewBag.Rol = new SelectList(await roles.GetAsync(), "Nombre", "Nombre", selected);
    }
}
