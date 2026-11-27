using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace frontendnet.Middlewares;

public class ApiExceptionFilter : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is not HttpRequestException ex) return;
        if (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            context.Result = new RedirectToActionResult("Index", "Auth", null);
        }
        else if (ex.StatusCode == HttpStatusCode.NotFound) context.Result = new NotFoundResult();
        else if (ex.StatusCode == HttpStatusCode.Forbidden) context.Result = new ForbidResult();
        else return;
        context.ExceptionHandled = true;
    }
}
