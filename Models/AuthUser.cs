using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class AuthUser
{
    public string Email { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Rol { get; set; } = "";
    public string Jwt { get; set; } = "";
}
