using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.ViewModels;

public class CompraEntradaViewModel
{
    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required]
    public DateOnly FechaCompra { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un proveedor.")]
    public int ProveedorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una farmacia.")]
    public int FarmaciaId { get; set; }

    public string? Observacion { get; set; }

    [MinLength(1, ErrorMessage = "Agrega al menos un medicamento.")]
    public List<CompraDetalleEntradaViewModel> Detalles { get; set; } = new()
    {
        new CompraDetalleEntradaViewModel()
    };
}

public class CompraDetalleEntradaViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un medicamento.")]
    public int MedicamentoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; }

    [Range(typeof(decimal), "0.01", "999999999", ErrorMessage = "El precio debe ser mayor a cero.")]
    public decimal PrecioUnitario { get; set; }

    [Required(ErrorMessage = "Ingresa el código del lote.")]
    public string CodigoLote { get; set; } = string.Empty;

    public DateOnly? FechaFabricacion { get; set; }

    public DateOnly FechaVencimiento { get; set; }
}

