using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[Authorize(Roles = "Admin")] // Solo administradores
public class FarmaciasController : Controller
{
    private readonly IRepository<Farmacia> _repository;

    public FarmaciasController(IRepository<Farmacia> repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _repository.GetAllAsync());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new Farmacia());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Farmacia farmacia)
    {
        if (!ModelState.IsValid)
            return View(farmacia);

        try
        {
            await _repository.AddAsync(farmacia);
            await _repository.SaveChangesAsync();

            TempData["Mensaje"] = "Farmacia registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Nit", "No se pudo registrar la farmacia. Comprueba que el NIT no esté registrado.");
            return View(farmacia);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var farmacia = await _repository.GetByIdAsync(id);
        return farmacia == null ? NotFound() : View(farmacia);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Farmacia farmacia)
    {
        if (id != farmacia.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(farmacia);

        try
        {
            _repository.Update(farmacia);
            await _repository.SaveChangesAsync();

            TempData["Mensaje"] = "Farmacia actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Nit", "No se pudo actualizar. Comprueba que el NIT no esté registrado en otra farmacia.");
            return View(farmacia);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var farmacia = await _repository.GetByIdAsync(id);
        return farmacia == null ? NotFound() : View(farmacia);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var farmacia = await _repository.GetByIdAsync(id);

        if (farmacia == null)
            return NotFound();

        try
        {
            _repository.Remove(farmacia);
            await _repository.SaveChangesAsync();

            TempData["Mensaje"] = "Farmacia eliminada correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar esta farmacia porque tiene medicamentos asociados.";
        }

        return RedirectToAction(nameof(Index));
    }
}
