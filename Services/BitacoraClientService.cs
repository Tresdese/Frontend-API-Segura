using frontendnet.Models;

namespace frontendnet.Services;

public class BitacoraClientService(HttpClient client)
{
    public async Task<List<Bitacora>> GetAsync() => await client.GetFromJsonAsync<List<Bitacora>>("api/bitacora") ?? [];
}
