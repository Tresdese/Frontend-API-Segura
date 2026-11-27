using frontendnet.Models;
using frontendnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace frontendnet;

[Authorize(Roles = "Administrador")]
public class CategoriasController(CategoriasClientService service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await service.GetAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var item = await service.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new Categoria());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(Categoria item)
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

        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();

        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, Categoria item)
    {
        if (id != item.CategoriaId) return BadRequest();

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

        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();

        if (item.Protegida) return Forbid();
        return View(item);
    }

    [HttpPost, ActionName("Eliminar")]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();
        if (item.Protegida) return Forbid();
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
}
