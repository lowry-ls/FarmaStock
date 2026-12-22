using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[Authorize(Roles = "Admin")] // Solo administradores
public class ProveedoresController : Controller
{
    private readonly IRepository<Proveedor> _repository;

    public ProveedoresController(IRepository<Proveedor> repository)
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
        return View(new Proveedor());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Proveedor proveedor)
    {
        if (!ModelState.IsValid)
            return View(proveedor);

        try
        {
            await _repository.AddAsync(proveedor);
            await _repository.SaveChangesAsync();

            TempData["Mensaje"] = "Proveedor registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No se pudo registrar el proveedor. Comprueba los datos ingresados.");
            return View(proveedor);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var proveedor = await _repository.GetByIdAsync(id);
        return proveedor == null ? NotFound() : View(proveedor);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Proveedor proveedor)
    {
        if (id != proveedor.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(proveedor);

        try
        {
            _repository.Update(proveedor);
            await _repository.SaveChangesAsync();

            TempData["Mensaje"] = "Proveedor actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "No se pudo actualizar el proveedor.");
            return View(proveedor);
        }
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var proveedor = await _repository.GetByIdAsync(id);
        return proveedor == null ? NotFound() : View(proveedor);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var proveedor = await _repository.GetByIdAsync(id);

        if (proveedor == null)
            return NotFound();

        try
        {
            _repository.Remove(proveedor);
            await _repository.SaveChangesAsync();

            TempData["Mensaje"] = "Proveedor eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "No se puede eliminar este proveedor porque tiene compras asociadas.";
        }

        return RedirectToAction(nameof(Index));
    }
}
