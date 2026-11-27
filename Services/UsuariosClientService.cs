using frontendnet.Models;

namespace frontendnet.Services;

public class UsuariosClientService(HttpClient client)
{
    public async Task<List<Usuario>> GetAsync() => await client.GetFromJsonAsync<List<Usuario>>("api/usuarios") ?? [];

    public Task<Usuario?> GetAsync(string id) => client.GetFromJsonAsync<Usuario>($"api/usuarios/{Uri.EscapeDataString(id)}");

    public async Task PostAsync(UsuarioPwd item)
    {
        using var response = await client.PostAsJsonAsync("api/usuarios", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task PutAsync(Usuario item)
    {
        using var response = await client.PutAsJsonAsync($"api/usuarios/{Uri.EscapeDataString(item.Email)}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(string id)
    {
        using var response = await client.DeleteAsync($"api/usuarios/{Uri.EscapeDataString(id)}");
        response.EnsureSuccessStatusCode();
    }
}
