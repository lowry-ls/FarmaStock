using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required, StringLength(80, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descripcion { get; set; }

    public bool Activa { get; set; } = true;

    public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
}
