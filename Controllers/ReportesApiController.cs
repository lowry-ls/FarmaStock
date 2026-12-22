using Actividad04Middleware.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[ApiController]
[Route("api/Reportes")]
[Authorize]
public class ReportesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReportesApiController(ApplicationDbContext context) => _context = context;

    [HttpGet("datos-grafico")]
    public async Task<IActionResult> GetDatosGrafico()
    {
        var medicamentos = await _context.Medicamentos
            .AsNoTracking()
            .GroupBy(m => m.Categoria != null ? m.Categoria.Nombre : "Sin categoría")
            .Select(g => new { Etiqueta = g.Key, Valor = g.Count() })
            .ToListAsync();

        var stock = await _context.Lotes
            .AsNoTracking()
            .GroupBy(l => l.Medicamento!.Categoria != null ? l.Medicamento.Categoria.Nombre : "Sin categoría")
            .Select(g => new { Etiqueta = g.Key, Valor = g.Sum(l => l.CantidadActual) })
            .ToListAsync();

        return Ok(new { medicamentos, stock });
    }
}
