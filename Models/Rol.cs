using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Rol
{
    public string Id { get; set; } = "";
    [Required, Display(Name = "Rol")]
    public string Nombre { get; set; } = "";
}
