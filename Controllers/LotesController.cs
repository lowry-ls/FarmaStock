using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Data;
using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[Authorize] // Solo usuarios con sesión iniciada
public class LotesController : Controller
{
    private readonly ApplicationDbContext _context;

    public LotesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? buscar, string? estado)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var limite = hoy.AddDays(90);

        var consulta = _context.Lotes
            .AsNoTracking()
            .Include(l => l.Medicamento)
            .AsQueryable();

        ViewBag.TotalLotes = await _context.Lotes.CountAsync();

        ViewBag.Vencidos = await _context.Lotes
            .CountAsync(l => l.FechaVencimiento < hoy && l.CantidadActual > 0);

        ViewBag.PorVencer = await _context.Lotes
            .CountAsync(l => l.FechaVencimiento >= hoy
                && l.FechaVencimiento <= limite
                && l.CantidadActual > 0);

        ViewBag.Vigentes = await _context.Lotes
            .CountAsync(l => l.FechaVencimiento > limite && l.CantidadActual > 0);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();

            consulta = consulta.Where(l =>
                l.CodigoLote.Contains(termino) ||
                l.Medicamento != null && l.Medicamento.Nombre.Contains(termino));
        }

        switch (estado?.ToLower())
        {
            case "vencidos":
                consulta = consulta.Where(l =>
                    l.FechaVencimiento < hoy && l.CantidadActual > 0);
                break;

            case "por-vencer":
                consulta = consulta.Where(l =>
                    l.FechaVencimiento >= hoy &&
                    l.FechaVencimiento <= limite &&
                    l.CantidadActual > 0);
                break;

            case "vigentes":
                consulta = consulta.Where(l =>
                    l.FechaVencimiento > limite && l.CantidadActual > 0);
                break;
        }

        ViewBag.Buscar = buscar;
        ViewBag.Estado = estado;

        var lotes = await consulta
            .OrderBy(l => l.FechaVencimiento)
            .ThenBy(l => l.CodigoLote)
            .ToListAsync();

        return View(lotes);
    }
}

