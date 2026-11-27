using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Producto
{
    [Display(Name = "Id")]
    public int? ProductoId { get; set; }
    [Required, Display(Name = "Título")]
    public string Titulo { get; set; } = "";
    [Required, DataType(DataType.MultilineText)]
    public string Descripcion { get; set; } = "Sin descripción";
    [Required, Range(typeof(decimal), "0", "999999999"), DataType(DataType.Currency)]
    public decimal Precio { get; set; }
    [Display(Name = "Portada")]
    public int? ArchivoId { get; set; }
    public bool Protegida { get; set; }
    public ICollection<Categoria>? Categorias { get; set; }
}
