using System.ComponentModel.DataAnnotations;

namespace frontendnet.Models;

public class Bitacora
{
    public int? BitacoraId { get; set; }
    public string? Accion { get; set; }
    public string? ElementoId { get; set; }
    public string? IP { get; set; }
    public string? Usuario { get; set; }
    public DateTime? Fecha { get; set; }
}
