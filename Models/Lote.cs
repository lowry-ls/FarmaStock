using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Actividad04Middleware.Models;

public class Lote
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string CodigoLote { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CantidadInicial { get; set; }

    [Range(0, int.MaxValue)]
    public int CantidadActual { get; set; }

    public DateOnly? FechaFabricacion { get; set; }

    [Required]
    public DateOnly FechaVencimiento { get; set; }

    [Range(0.01, 999999999999.99)]
    public decimal PrecioCompra { get; set; }

    public int MedicamentoId { get; set; }
    public Medicamento? Medicamento { get; set; }

    public int? DetalleCompraId { get; set; }
    public DetalleCompra? DetalleCompra { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}
