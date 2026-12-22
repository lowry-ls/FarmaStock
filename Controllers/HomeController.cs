using Microsoft.AspNetCore.Authorization;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Actividad04Middleware.Data;
using Actividad04Middleware.Models;

namespace Actividad04Middleware.Controllers;

[Authorize] // Solo usuarios con sesión iniciada
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> Index()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var limite = hoy.AddDays(30);

        var medicamentos = await _context.Medicamentos
            .Include(m => m.Lotes)
            .ToListAsync();

        ViewBag.TotalMedicamentos = medicamentos.Count;
        ViewBag.TotalLotes = await _context.Lotes.CountAsync();

        ViewBag.StockBajo = medicamentos.Count(m =>
            m.Lotes.Sum(l => l.CantidadActual) <= m.StockMinimo);

        ViewBag.ProximosVencer = await _context.Lotes.CountAsync(l =>
            l.FechaVencimiento >= hoy &&
            l.FechaVencimiento <= limite);

        ViewBag.Medicamentos = medicamentos
            .OrderByDescending(m => m.Id)
            .Take(5)
            .ToList();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

