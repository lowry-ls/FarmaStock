
using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Lote
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código del lote es obligatorio.")]
    [StringLength(50)]
    public string CodigoLote { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa.")]
    public int Cantidad { get; set; }

    [Required]
    public DateOnly FechaVencimiento { get; set; }

    [Range(typeof(decimal), "0.01", "999999999999.99",
        ErrorMessage = "El precio de compra debe ser mayor que cero.")]
    public decimal PrecioCompra { get; set; }

    // Relación con Medicamento.
    [Required]
    public int MedicamentoId { get; set; }

    public Medicamento Medicamento { get; set; } = null!;
}
