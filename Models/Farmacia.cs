
using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Farmacia
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la farmacia es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(200)]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El NIT es obligatorio.")]
    [StringLength(20)]
    public string Nit { get; set; } = string.Empty;

    // Una farmacia puede tener muchos medicamentos.
    public ICollection<Medicamento> Medicamentos { get; set; }
        = new List<Medicamento>();
}
