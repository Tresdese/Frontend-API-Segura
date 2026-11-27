using System.Net.Http.Headers;
using frontendnet.Models;

namespace frontendnet.Services;

public class ArchivosClientService(HttpClient client)
{
    public async Task<List<Archivo>> GetAsync() => await client.GetFromJsonAsync<List<Archivo>>("api/archivos") ?? [];
    public Task<Archivo?> GetAsync(int id) => client.GetFromJsonAsync<Archivo>($"api/archivos/{id}/detalle");
    public Task PostAsync(Upload item) => SendAsync(HttpMethod.Post, "api/archivos", item);
    public Task PutAsync(Upload item) => SendAsync(HttpMethod.Put, $"api/archivos/{item.ArchivoId}", item);

    private async Task SendAsync(HttpMethod method, string url, Upload item)
    {
        var file = item.Portada ?? throw new InvalidOperationException();
        using var form = new MultipartFormDataContent();
        using var content = new StreamContent(file.OpenReadStream());
        content.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType);
        form.Add(content, "file", file.FileName);
        using var request = new HttpRequestMessage(method, url) { Content = form };
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        using var response = await client.DeleteAsync($"api/archivos/{id}");
        response.EnsureSuccessStatusCode();
    }
}
