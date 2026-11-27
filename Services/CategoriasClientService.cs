using frontendnet.Models;

namespace frontendnet.Services;

public class CategoriasClientService(HttpClient client)
{
    public async Task<List<Categoria>> GetAsync() => await client.GetFromJsonAsync<List<Categoria>>("api/categorias") ?? [];

    public Task<Categoria?> GetAsync(int id) => client.GetFromJsonAsync<Categoria>($"api/categorias/{id}");

    public async Task PostAsync(Categoria item)
    {
        using var response = await client.PostAsJsonAsync("api/categorias", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task PutAsync(Categoria item)
    {
        using var response = await client.PutAsJsonAsync($"api/categorias/{item.CategoriaId}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        using var response = await client.DeleteAsync($"api/categorias/{id}");
        response.EnsureSuccessStatusCode();
    }
}
