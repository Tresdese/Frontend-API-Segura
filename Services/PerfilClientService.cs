namespace frontendnet.Services;

public class PerfilClientService(HttpClient client)
{
    public Task<string> ObtenTiempoAsync() => client.GetStringAsync("api/auth/tiempo");
}
