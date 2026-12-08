using Microsoft.AspNetCore.Mvc;
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Models;

namespace Actividad04Middleware.Controllers;

public class MedicamentosController : Controller
{
    private readonly IRepository<Medicamento> _medicamentoRepo;

    public MedicamentosController(IRepository<Medicamento> medicamentoRepo)
    {
        _medicamentoRepo = medicamentoRepo;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _medicamentoRepo.GetAllAsync();
        return View(items);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Medicamento model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _medicamentoRepo.AddAsync(model);
        await _medicamentoRepo.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}