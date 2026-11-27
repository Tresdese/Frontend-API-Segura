using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Upload
{
    public int? ArchivoId { get; set; }
    public string? Nombre { get; set; }
    [Required, DataType(DataType.Upload)]
    public IFormFile? Portada { get; set; }
}
