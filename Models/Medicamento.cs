
using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Medicamento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El principio activo es obligatorio.")]
    [StringLength(120)]
    public string PrincipioActivo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La presentación es obligatoria.")]
    [StringLength(80)]
    public string Presentacion { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    public int StockMinimo { get; set; }

    // Relación con Farmacia.
    [Required]
    public int FarmaciaId { get; set; }

    public Farmacia Farmacia { get; set; } = null!;

    // Un medicamento puede tener varios lotes.
    public ICollection<Lote> Lotes { get; set; }
        = new List<Lote>();
}