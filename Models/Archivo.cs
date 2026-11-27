using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Archivo
{
    public int? ArchivoId { get; set; }
    public string? Mime { get; set; }
    public string? Nombre { get; set; }
    public int? Size { get; set; }
    public bool InDb { get; set; } = true;
}
