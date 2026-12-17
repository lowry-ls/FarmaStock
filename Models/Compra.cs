using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Compra
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string NumeroDocumento { get; set; } = string.Empty;

    public DateOnly FechaCompra { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(1, int.MaxValue)]
    public int ProveedorId { get; set; }

    public Proveedor? Proveedor { get; set; }

    [Range(1, int.MaxValue)]
    public int FarmaciaId { get; set; }

    public Farmacia? Farmacia { get; set; }

    [StringLength(300)]
    public string? Observacion { get; set; }

    [Required, StringLength(15)]
    public string Estado { get; set; } = "REGISTRADA";

    [Range(0, 999999999999.99)]
    public decimal Total { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public ICollection<DetalleCompra> Detalles { get; set; } = new List<DetalleCompra>();
}
