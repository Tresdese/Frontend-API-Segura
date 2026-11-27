using frontendnet.Models;
using frontendnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace frontendnet;

[Authorize(Roles = "Administrador")]
public class ArchivosController(ArchivosClientService service, IConfiguration configuration) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');

        return View(await service.GetAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');

        return View(new Upload());
    }

    [HttpPost]
    public async Task<IActionResult> Crear(Upload item)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        ValidarArchivo(item);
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
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();

        return View(new Upload { ArchivoId = item.ArchivoId, Nombre = item.Nombre });
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, Upload item)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        if (id != item.ArchivoId) return BadRequest();

        ValidarArchivo(item);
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
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();

        return View(item);
    }

    [HttpPost, ActionName("Eliminar")]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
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
            ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
            return View("Eliminar", item);
        }
    }

    private void ValidarArchivo(Upload item)
    {
        if (item.Portada is null) return;
        if (item.Portada.Length == 0 || item.Portada.Length > 100 * 1024)
            ModelState.AddModelError("Portada", "El tamaño máximo es 100 KB y el archivo no puede estar vacío.");
        if (!string.Equals(item.Portada.ContentType, "image/jpeg", StringComparison.OrdinalIgnoreCase) || !new[] { ".jpg", ".jpeg" }.Contains(Path.GetExtension(item.Portada.FileName).ToLowerInvariant()))
            ModelState.AddModelError("Portada", "Solo se permiten archivos JPG.");
    }
}
