
using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Medicamento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 120 caracteres.")]
    [Display(Name = "Nombre del medicamento")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El principio activo es obligatorio.")]
    [StringLength(120, MinimumLength = 2,
        ErrorMessage = "El principio activo debe tener entre 2 y 120 caracteres.")]
    [Display(Name = "Principio activo")]
    public string PrincipioActivo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La presentación es obligatoria.")]
    [StringLength(80,
        ErrorMessage = "La presentación no puede superar los 80 caracteres.")]
    [Display(Name = "Presentación")]
    public string Presentacion { get; set; } = string.Empty;

    [Range(0, int.MaxValue,
        ErrorMessage = "El stock mínimo no puede ser negativo.")]
    [Display(Name = "Stock mínimo")]
    public int StockMinimo { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Debes seleccionar una farmacia.")]
    [Display(Name = "Farmacia")]
    public int FarmaciaId { get; set; }

    public Farmacia Farmacia { get; set; } = null!;

    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
}
