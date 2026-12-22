using Microsoft.AspNetCore.Authorization;

using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Actividad04Middleware.Controllers;

[Authorize] // Solo usuarios con sesión iniciada
public class MedicamentosController : Controller
{
    private readonly IRepository<Medicamento> _medicamentoRepo;
    private readonly IRepository<Farmacia> _farmaciaRepo;

    public MedicamentosController(
        IRepository<Medicamento> medicamentoRepo,
        IRepository<Farmacia> farmaciaRepo)
    {
        _medicamentoRepo = medicamentoRepo;
        _farmaciaRepo = farmaciaRepo;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var medicamentos = await _medicamentoRepo.GetAllAsync();
        return View(medicamentos);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarFarmaciasAsync();
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Medicamento model)
    {
        if (!ModelState.IsValid)
        {
            await CargarFarmaciasAsync(model.FarmaciaId);
            return View(model);
        }

        await _medicamentoRepo.AddAsync(model);
        await _medicamentoRepo.SaveChangesAsync();

        TempData["Mensaje"] = "Medicamento registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarFarmaciasAsync(int? farmaciaSeleccionada = null)
    {
        var farmacias = await _farmaciaRepo.GetAllAsync();

        ViewBag.Farmacias = new SelectList(
            farmacias,
            "Id",
            "Nombre",
            farmaciaSeleccionada
        );
    }
}
