using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Data;
using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[Authorize] // Solo usuarios con sesión iniciada
public class MovimientosInventarioController : Controller
{
    private readonly ApplicationDbContext _context;

    private static readonly string[] TiposMovimiento =
    [
        "ENTRADA",
        "SALIDA",
        "AJUSTE_POSITIVO",
        "AJUSTE_NEGATIVO",
        "DEVOLUCION",
        "VENCIMIENTO"
    ];

    public MovimientosInventarioController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? buscar,
        string? tipo,
        DateTime? desde,
        DateTime? hasta)
    {
        var consulta = _context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Lote)
                .ThenInclude(l => l!.Medicamento)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();

            consulta = consulta.Where(m =>
                m.Lote != null &&
                (
                    m.Lote!.CodigoLote.Contains(termino) ||
                    (m.Lote.Medicamento != null &&
                     m.Lote.Medicamento.Nombre.Contains(termino))
                ));
        }

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            consulta = consulta.Where(m => m.Tipo == tipo);
        }

        if (desde.HasValue)
        {
            consulta = consulta.Where(m =>
                m.FechaMovimiento >= DateTime.SpecifyKind(desde.Value, DateTimeKind.Utc));
        }

        if (hasta.HasValue)
        {
            var limite = DateTime.SpecifyKind(hasta.Value.Date.AddDays(1), DateTimeKind.Utc);

            consulta = consulta.Where(m =>
                m.FechaMovimiento < limite);
        }

        ViewBag.Buscar = buscar;
        ViewBag.Tipo = tipo;
        ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
        ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");
        ViewBag.Tipos = TiposMovimiento;

        var movimientos = await consulta
            .OrderByDescending(m => m.FechaMovimiento)
            .ToListAsync();

        return View(movimientos);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await CargarLotes();
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovimientoInventario movimiento)
    {
        if (!TiposMovimiento.Contains(movimiento.Tipo))
        {
            ModelState.AddModelError(
                nameof(movimiento.Tipo),
                "Tipo de movimiento no válido.");
        }

        if (!ModelState.IsValid)
        {
            await CargarLotes(movimiento.LoteId);
            return View(movimiento);
        }

        var loteExiste = await _context.Lotes
            .AnyAsync(l => l.Id == movimiento.LoteId);

        if (!loteExiste)
        {
            ModelState.AddModelError(
                nameof(movimiento.LoteId),
                "Selecciona un lote válido.");

            await CargarLotes(movimiento.LoteId);
            return View(movimiento);
        }

        movimiento.FechaMovimiento = DateTime.UtcNow;

        _context.MovimientosInventario.Add(movimiento);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Exito"] = "Movimiento registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "No se pudo registrar el movimiento. Comprueba que exista stock suficiente y que los datos sean válidos.");

            await CargarLotes(movimiento.LoteId);
            return View(movimiento);
        }
    }

    private async Task CargarLotes(int? seleccionado = null)
    {
        var lotes = await _context.Lotes
            .AsNoTracking()
            .Include(l => l.Medicamento)
            .OrderBy(l => l.Medicamento != null
                ? l.Medicamento.Nombre
                : "")
            .ThenBy(l => l.CodigoLote)
            .Select(l => new
            {
                l.Id,
                Descripcion =
                    (l.Medicamento != null
                        ? l.Medicamento.Nombre
                        : "Medicamento no disponible")
                    + " - Lote: " + l.CodigoLote
                    + " - Disponible: " + l.CantidadActual
            })
            .ToListAsync();

        ViewBag.LoteId = new SelectList(
            lotes,
            "Id",
            "Descripcion",
            seleccionado);
    }
}

