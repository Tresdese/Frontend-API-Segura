using System.Security.Claims;
using frontendnet.Services;

namespace frontendnet.Middlewares;

public class RefrescaTokenDelegatingHandler(AuthClientService auth, IHttpContextAccessor accessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await base.SendAsync(request, cancellationToken);
        var user = accessor.HttpContext?.User;
        if (response.IsSuccessStatusCode && user?.Identity?.IsAuthenticated == true && response.Headers.TryGetValues("Set-Authorization", out var values))
        {
            var token = values.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(token))
            {
                if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) token = token[7..];
                var claims = user.Claims.Where(c => c.Type != "jwt").Append(new Claim("jwt", token));
                await auth.IniciaSesionAsync(claims);
            }
        }
        return response;
    }
}
