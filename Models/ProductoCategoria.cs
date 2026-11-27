using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class ProductoCategoria
{
    [Required, Display(Name = "Categoría")]
    public int? CategoriaId { get; set; }
    public string? Nombre { get; set; }
    public Producto? Producto { get; set; }
}
