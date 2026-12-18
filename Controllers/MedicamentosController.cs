
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Models;
using Actividad04Middleware.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Actividad04Middleware.Controllers;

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

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarFarmaciasAsync();
        return View();
    }


[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(MedicamentoCreateViewModel vm)
{
    if (!ModelState.IsValid)
    {
        await CargarFarmaciasAsync(vm.FarmaciaId);
        return View(vm);
    }

    var nuevoMedicamento = new Medicamento
    {
        Nombre = vm.Nombre,
        PrincipioActivo = vm.PrincipioActivo,
        Presentacion = vm.Presentacion,
        StockMinimo = vm.StockMinimo,
        FarmaciaId = vm.FarmaciaId
    };

    await _medicamentoRepo.AddAsync(nuevoMedicamento);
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
