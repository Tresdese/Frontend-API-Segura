using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Usuario
{
    public string? Id { get; set; }
    [Required, EmailAddress]
    public string Email { get; set; } = "";
    [Required]
    public string Nombre { get; set; } = "";
    [Required]
    public string Rol { get; set; } = "";
}
