using frontendnet.Models;
using frontendnet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace frontendnet;

[Authorize(Roles = "Administrador,Usuario")]
public class ProductosController(ProductosClientService service, CategoriasClientService categorias, ArchivosClientService archivos, IConfiguration configuration) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? s)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        ViewBag.Search = s;
        return View(await service.GetAsync(s));
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        await OpcionesAsync();
        return View(new Producto());
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(Producto item)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');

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

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();
        await OpcionesAsync(item.ArchivoId);
        return View(item);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Editar(int id, Producto item)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        if (id != item.ProductoId) return BadRequest();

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
        await OpcionesAsync(item.ArchivoId);
        return View(item);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();

        if (item.Protegida) return Forbid();
        return View(item);
    }

    [Authorize(Roles = "Administrador")]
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
            ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
            return View("Eliminar", item);
        }
    }

    private async Task OpcionesAsync(object? selected = null)
    {
        ViewBag.Archivo = new SelectList(await archivos.GetAsync(), "ArchivoId", "Nombre", selected);
    }

    [Authorize(Roles = "Administrador"), HttpGet]
    public async Task<IActionResult> Categorias(int id)
    {
        ViewBag.Url = configuration["UrlWebAPI"]?.TrimEnd('/');
        var item = await service.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Administrador"), HttpGet]
    public async Task<IActionResult> CategoriasAgregar(int id)
    {
        var item = await service.GetAsync(id);
        if (item is null) return NotFound();
        ViewBag.Categoria = new SelectList(await categorias.GetAsync(), "CategoriaId", "Nombre");
        return View("CategoriasAgregar", new ProductoCategoria { Producto = item });
    }

    [Authorize(Roles = "Administrador"), HttpPost]
    public async Task<IActionResult> CategoriasAgregar(int id, int categoriaid)
    {
        try
        {
            await service.PostAsync(id, categoriaid);
            return RedirectToAction(nameof(Categorias), new { id });
        }
        catch (HttpRequestException ex) when (ex.StatusCode != System.Net.HttpStatusCode.Unauthorized)
        {
            ModelState.AddModelError("", "No fue posible agregar la categoría.");
            return await CategoriasAgregar(id);
        }
    }

    [Authorize(Roles = "Administrador"), HttpGet]
    public async Task<IActionResult> CategoriasRemover(int id, int categoriaid)
    {
        var item = await service.GetAsync(id);
        var categoria = await categorias.GetAsync(categoriaid);
        if (item is null || categoria is null) return NotFound();
        return View("CategoriasRemover", new ProductoCategoria { Producto = item, CategoriaId = categoriaid, Nombre = categoria.Nombre });
    }

    [Authorize(Roles = "Administrador"), HttpPost, ActionName("CategoriasRemover")]
    public async Task<IActionResult> CategoriasRemoverConfirmado(int id, int categoriaid)
    {
        try
        {
            await service.DeleteAsync(id, categoriaid);
            return RedirectToAction(nameof(Categorias), new { id });
        }
        catch (HttpRequestException ex) when (ex.StatusCode != System.Net.HttpStatusCode.Unauthorized)
        {
            ModelState.AddModelError("", "No fue posible remover la categoría.");
            return await CategoriasRemover(id, categoriaid);
        }
    }
}
