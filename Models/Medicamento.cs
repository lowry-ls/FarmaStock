using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Medicamento
{
    public int Id { get; set; }

    [Required, StringLength(120, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 2)]
    public string PrincipioActivo { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Presentacion { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int StockMinimo { get; set; }

    [Range(1, int.MaxValue)]
    public int FarmaciaId { get; set; }

    public Farmacia? Farmacia { get; set; }

    public int? CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }

    [StringLength(50)]
    public string? CodigoBarras { get; set; }

    [StringLength(120)]
    public string? Laboratorio { get; set; }

    public bool RequiereReceta { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<Lote> Lotes { get; set; } = new List<Lote>();
}
