using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class DetalleCompra
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    public int CompraId { get; set; }

    public Compra? Compra { get; set; }

    [Range(1, int.MaxValue)]
    public int MedicamentoId { get; set; }

    public Medicamento? Medicamento { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    [Range(0.01, 999999999999.99)]
    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }

    public Lote? Lote { get; set; }
}
