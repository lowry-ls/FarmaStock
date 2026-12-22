using Microsoft.AspNetCore.Authorization;
using Actividad04Middleware.Data;
using Actividad04Middleware.Models;
using Actividad04Middleware.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Controllers;

[Authorize(Roles = "Admin")] // Solo administradores
public class ComprasController : Controller
{
    private readonly ApplicationDbContext _context;

    public ComprasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var compras = await _context.Compras
            .Include(c => c.Proveedor)
            .Include(c => c.Farmacia)
            .OrderByDescending(c => c.FechaCompra)
            .ToListAsync();

        return View(compras);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await CargarListasAsync();
        return View(new CompraEntradaViewModel());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompraEntradaViewModel modelo)
    {
        modelo.Detalles ??= new();

        if (modelo.Detalles.Count == 0)
            ModelState.AddModelError(nameof(modelo.Detalles), "Agrega al menos un medicamento.");

        await CargarListasAsync();

        if (!ModelState.IsValid)
            return View(modelo);

        await using var transaccion = await _context.Database.BeginTransactionAsync();

        try
        {
            var compra = new Compra
            {
                NumeroDocumento = modelo.NumeroDocumento.Trim(),
                FechaCompra = modelo.FechaCompra,
                ProveedorId = modelo.ProveedorId,
                FarmaciaId = modelo.FarmaciaId,
                Observacion = modelo.Observacion,
                Estado = "REGISTRADA",
                Total = modelo.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario),
                FechaRegistro = DateTime.UtcNow
            };

            _context.Compras.Add(compra);
            await _context.SaveChangesAsync();

            var detalles = modelo.Detalles.Select(d => new DetalleCompra
            {
                CompraId = compra.Id,
                MedicamentoId = d.MedicamentoId,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.PrecioUnitario
            }).ToList();

            _context.DetallesCompras.AddRange(detalles);
            await _context.SaveChangesAsync();

            var lotes = new List<Lote>();
            var movimientos = new List<MovimientoInventario>();

            for (var i = 0; i < detalles.Count; i++)
            {
                var entrada = modelo.Detalles[i];
                var detalle = detalles[i];

                var lote = new Lote
                {
                    CodigoLote = entrada.CodigoLote.Trim(),
                    CantidadInicial = entrada.Cantidad,
                    CantidadActual = 0,
                    FechaFabricacion = entrada.FechaFabricacion,
                    FechaVencimiento = entrada.FechaVencimiento,
                    PrecioCompra = entrada.PrecioUnitario,
                    MedicamentoId = entrada.MedicamentoId,
                    DetalleCompraId = detalle.Id,
                    FechaRegistro = DateTime.UtcNow
                };

                lotes.Add(lote);
            }

            _context.Lotes.AddRange(lotes);
            await _context.SaveChangesAsync();

            for (var i = 0; i < lotes.Count; i++)
            {
                movimientos.Add(new MovimientoInventario
                {
                    LoteId = lotes[i].Id,
                    Tipo = "ENTRADA",
                    Cantidad = modelo.Detalles[i].Cantidad,
                    Referencia = compra.NumeroDocumento,
                    Motivo = "Entrada por compra",
                    FechaMovimiento = DateTime.UtcNow
                });
            }

            _context.MovimientosInventario.AddRange(movimientos);
            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            TempData["Mensaje"] = "Compra registrada y existencias actualizadas correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();
            ModelState.AddModelError(string.Empty,
                "No se pudo registrar la compra. Verifica el documento, los códigos de lote y los datos relacionados.");
            return View(modelo);
        }
        catch
        {
            await transaccion.RollbackAsync();
            ModelState.AddModelError(string.Empty,
                "Ocurrió un error al registrar la compra y se revirtieron los cambios.");
            return View(modelo);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var compra = await _context.Compras
            .Include(c => c.Proveedor)
            .Include(c => c.Farmacia)
            .Include(c => c.Detalles)
                .ThenInclude(d => d.Medicamento)
            .Include(c => c.Detalles)
                .ThenInclude(d => d.Lote)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (compra == null)
            return NotFound();

        return View(compra);
    }

    private async Task CargarListasAsync()
    {
        ViewBag.Proveedores = new SelectList(
            await _context.Proveedores
                .Where(p => p.Activo)
                .OrderBy(p => p.RazonSocial)
                .ToListAsync(),
            "Id", "RazonSocial");

        ViewBag.Farmacias = new SelectList(
            await _context.Farmacias
                .OrderBy(f => f.Nombre)
                .ToListAsync(),
            "Id", "Nombre");

        ViewBag.Medicamentos = await _context.Medicamentos.Where(m => m.Activo).OrderBy(m => m.Nombre).ToListAsync();
    }
}

