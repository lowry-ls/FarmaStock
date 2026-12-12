using System.ComponentModel.DataAnnotations;

namespace Actividad04Middleware.Models;

public class Proveedor
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 2)]
    public string RazonSocial { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Nit { get; set; }

    [StringLength(100)]
    public string? Contacto { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [EmailAddress, StringLength(120)]
    public string? Correo { get; set; }

    [StringLength(200)]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Compra> Compras { get; set; } = new List<Compra>();
}
