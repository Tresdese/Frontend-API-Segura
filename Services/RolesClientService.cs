using frontendnet.Models;

namespace frontendnet.Services;

public class RolesClientService(HttpClient client)
{
    public async Task<List<Rol>> GetAsync() => await client.GetFromJsonAsync<List<Rol>>("api/roles") ?? [];
}
