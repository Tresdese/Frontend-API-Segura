using frontendnet.Models;

namespace frontendnet.Services;

public class ProductosClientService(HttpClient client)
{
    public async Task<List<Producto>> GetAsync(string? search = null) => await client.GetFromJsonAsync<List<Producto>>($"api/productos?s={Uri.EscapeDataString(search ?? "")}") ?? [];

    public Task<Producto?> GetAsync(int id) => client.GetFromJsonAsync<Producto>($"api/productos/{id}");

    public async Task PostAsync(Producto item)
    {
        using var response = await client.PostAsJsonAsync("api/productos", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task PutAsync(Producto item)
    {
        using var response = await client.PutAsJsonAsync($"api/productos/{item.ProductoId}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        using var response = await client.DeleteAsync($"api/productos/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task PostAsync(int id, int categoriaid)
    {
        using var response = await client.PostAsJsonAsync($"api/productos/{id}/categoria", new { categoriaid });
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id, int categoriaid)
    {
        using var response = await client.DeleteAsync($"api/productos/{id}/categoria/{categoriaid}");
        response.EnsureSuccessStatusCode();
    }
}
