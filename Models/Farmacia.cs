using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Farmacia
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Direccion { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(20)]
    public string? Nit { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
}
