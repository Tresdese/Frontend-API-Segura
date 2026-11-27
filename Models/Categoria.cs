using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Categoria
{
    [Display(Name = "Id")]
    public int? CategoriaId { get; set; }
    [Required]
    public string Nombre { get; set; } = "";
    public bool Protegida { get; set; }
}
