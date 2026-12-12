using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class MovimientoInventario
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int LoteId { get; set; }

    public Lote? Lote { get; set; }

    [Required, StringLength(20)]
    public string Tipo { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    [StringLength(80)]
    public string? Referencia { get; set; }

    [StringLength(250)]
    public string? Motivo { get; set; }

    public DateTime FechaMovimiento { get; set; } = DateTime.UtcNow;
}
