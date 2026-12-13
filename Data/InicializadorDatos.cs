using Actividad04Middleware.Models;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Data;

public static class InicializadorDatos
{
    public static async Task InicializarAsync(ApplicationDbContext db)
    {
        // 1. Farmacia principal
        var farmacia = await db.Farmacias
            .FirstOrDefaultAsync(f => f.Nombre == "Farmacia Principal");

        if (farmacia == null)
        {
            farmacia = new Farmacia
            {
                Nombre = "Farmacia Principal",
                Direccion = "Dirección pendiente de configurar"
            };

            db.Farmacias.Add(farmacia);
            await db.SaveChangesAsync();
        }

        // 2. Categorías iniciales
        var nombresCategorias = new[]
        {
            "Analgésicos",
            "Antibióticos",
            "Antialérgicos",
            "Antiinflamatorios",
            "Vitaminas y suplementos",
            "Gastrointestinales",
            "Dermatológicos"
        };

        foreach (var nombre in nombresCategorias)
        {
            if (!await db.Categorias.AnyAsync(c => c.Nombre == nombre))
            {
                db.Categorias.Add(new Categoria
                {
                    Nombre = nombre,
                    Descripcion = "Categoría inicial del catálogo",
                    Activa = true
                });
            }
        }

        await db.SaveChangesAsync();

        var categorias = await db.Categorias
            .Where(c => nombresCategorias.Contains(c.Nombre))
            .ToDictionaryAsync(c => c.Nombre, c => c.Id);

        // 3. Proveedor de demostración
        const string nombreProveedor = "Proveedor de demostración";

        if (!await db.Proveedores.AnyAsync(
            p => p.RazonSocial == nombreProveedor))
        {
            db.Proveedores.Add(new Proveedor
            {
                RazonSocial = nombreProveedor,
                Activo = true
            });
        }

        // 4. Medicamentos de ejemplo
        var medicamentos = new[]
        {
            new {
                Codigo = "DEMO-MED-001",
                Nombre = "Paracetamol 500 mg",
                Principio = "Paracetamol",
                Presentacion = "Tabletas",
                Categoria = "Analgésicos",
                Receta = false
            },
            new {
                Codigo = "DEMO-MED-002",
                Nombre = "Ibuprofeno 400 mg",
                Principio = "Ibuprofeno",
                Presentacion = "Tabletas",
                Categoria = "Antiinflamatorios",
                Receta = false
            },
            new {
                Codigo = "DEMO-MED-003",
                Nombre = "Loratadina 10 mg",
                Principio = "Loratadina",
                Presentacion = "Tabletas",
                Categoria = "Antialérgicos",
                Receta = false
            },
            new {
                Codigo = "DEMO-MED-004",
                Nombre = "Amoxicilina 500 mg",
                Principio = "Amoxicilina",
                Presentacion = "Cápsulas",
                Categoria = "Antibióticos",
                Receta = true
            },
            new {
                Codigo = "DEMO-MED-005",
                Nombre = "Vitamina C 500 mg",
                Principio = "Ácido ascórbico",
                Presentacion = "Tabletas",
                Categoria = "Vitaminas y suplementos",
                Receta = false
            }
        };

        foreach (var item in medicamentos)
        {
            if (!await db.Medicamentos.AnyAsync(
                m => m.CodigoBarras == item.Codigo))
            {
                db.Medicamentos.Add(new Medicamento
                {
                    CodigoBarras = item.Codigo,
                    Nombre = item.Nombre,
                    PrincipioActivo = item.Principio,
                    Presentacion = item.Presentacion,
                    StockMinimo = 5,
                    FarmaciaId = farmacia.Id,
                    CategoriaId = categorias[item.Categoria],
                    Laboratorio = "Genérico (demostración)",
                    RequiereReceta = item.Receta,
                    Activo = true
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
