using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Data;
using Actividad04Middleware.Models;
using Actividad04Middleware.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[Authorize(Roles = "Admin")] // Solo administradores
public class ReportesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Descarga del reporte en el formato que elija el usuario
    [HttpGet]
    public async Task<IActionResult> Descargar(
        string formato,
        [FromServices] Actividad04Middleware.Services.IReportService servicio)
    {
        if (formato != "pdf" && formato != "excel")
            return BadRequest("Formato no válido.");

        var productos = await servicio.ObtenerProductosAsync();
        var nombre = $"Inventario_{DateTime.Now:yyyyMMdd_HHmm}";

        return formato == "pdf"
            ? File(servicio.GenerarPdfProductos(productos), "application/pdf", nombre + ".pdf")
            : File(servicio.GenerarExcelProductos(productos),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombre + ".xlsx");
    }

    
    public async Task<IActionResult> Index()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var limite = hoy.AddDays(90);

        var medicamentos = await _context.Medicamentos
            .AsNoTracking()
            .ToListAsync();

        var lotes = await _context.Lotes
            .AsNoTracking()
            .Include(l => l.Medicamento)
            .ToListAsync();

        var movimientos = await _context.MovimientosInventario
            .AsNoTracking()
            .Include(m => m.Lote)
                .ThenInclude(l => l!.Medicamento)
            .OrderByDescending(m => m.FechaMovimiento)
            .Take(10)
            .ToListAsync();

        var stockPorMedicamento = lotes
            .GroupBy(l => l.MedicamentoId)
            .ToDictionary(
                grupo => grupo.Key,
                grupo => grupo.Sum(l => l.CantidadActual));

        var reporte = new ReporteInventarioViewModel
        {
            TotalMedicamentos = medicamentos.Count,
            TotalUnidades = lotes.Sum(l => l.CantidadActual),
            TotalLotes = lotes.Count,

            LotesPorVencer = lotes.Count(l =>
                l.CantidadActual > 0 &&
                l.FechaVencimiento >= hoy &&
                l.FechaVencimiento <= limite),

            LotesVencidos = lotes.Count(l =>
                l.CantidadActual > 0 &&
                l.FechaVencimiento < hoy),

            MedicamentosBajoStock = medicamentos
                .Select(m => new MedicamentoStockReporteViewModel
                {
                    Nombre = m.Nombre,
                    StockActual = stockPorMedicamento.GetValueOrDefault(m.Id),
                    StockMinimo = m.StockMinimo
                })
                .Where(m => m.StockActual <= m.StockMinimo)
                .OrderBy(m => m.StockActual)
                .ToList(),

            LotesPorVencerDetalle = lotes
                .Where(l => l.CantidadActual > 0 &&
                            l.FechaVencimiento >= hoy &&
                            l.FechaVencimiento <= limite)
                .OrderBy(l => l.FechaVencimiento)
                .Select(l => new LoteReporteViewModel
                {
                    Medicamento = l.Medicamento != null
                        ? l.Medicamento.Nombre
                        : "No disponible",
                    CodigoLote = l.CodigoLote,
                    CantidadActual = l.CantidadActual,
                    FechaVencimiento = l.FechaVencimiento
                })
                .ToList(),

            LotesVencidosDetalle = lotes
                .Where(l => l.CantidadActual > 0 &&
                            l.FechaVencimiento < hoy)
                .OrderBy(l => l.FechaVencimiento)
                .Select(l => new LoteReporteViewModel
                {
                    Medicamento = l.Medicamento != null
                        ? l.Medicamento.Nombre
                        : "No disponible",
                    CodigoLote = l.CodigoLote,
                    CantidadActual = l.CantidadActual,
                    FechaVencimiento = l.FechaVencimiento
                })
                .ToList(),

            MovimientosRecientes = movimientos
                .Select(m => new MovimientoReporteViewModel
                {
                    Medicamento = m.Lote?.Medicamento?.Nombre
                        ?? "No disponible",
                    CodigoLote = m.Lote?.CodigoLote
                        ?? "No disponible",
                    Tipo = m.Tipo,
                    Cantidad = m.Cantidad,
                    FechaMovimiento = m.FechaMovimiento
                })
                .ToList()
        };

        return View(reporte);
    }
}
