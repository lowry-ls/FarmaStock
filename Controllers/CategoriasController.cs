using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Mvc;

namespace Actividad04Middleware.Controllers;

[Authorize] // Solo usuarios con sesión iniciada
public class CategoriasController : Controller
{
    private readonly IRepository<Categoria> _repository;

    public CategoriasController(IRepository<Categoria> repository)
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
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Categoria categoria)
    {
        if (!ModelState.IsValid)
            return View(categoria);

        await _repository.AddAsync(categoria);
        await _repository.SaveChangesAsync();

        TempData["Mensaje"] = "Categoría registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        return categoria == null ? NotFound() : View(categoria);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Categoria categoria)
    {
        if (id != categoria.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(categoria);

        _repository.Update(categoria);
        await _repository.SaveChangesAsync();

        TempData["Mensaje"] = "Categoría actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);
        return categoria == null ? NotFound() : View(categoria);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var categoria = await _repository.GetByIdAsync(id);

        if (categoria == null)
            return NotFound();

        _repository.Remove(categoria);
        await _repository.SaveChangesAsync();

        TempData["Mensaje"] = "Categoría eliminada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
