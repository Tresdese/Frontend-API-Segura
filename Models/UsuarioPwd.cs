using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class UsuarioPwd
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";
    [Required, MinLength(6), DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Password { get; set; } = "";
    [Required]
    public string Nombre { get; set; } = "";
    [Required]
    public string Rol { get; set; } = "";
}
