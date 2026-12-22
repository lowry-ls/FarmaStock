using Actividad04Middleware.Models;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Data;

// Datos de ejemplo con fechas relativas a hoy, para ver todos los estados.
public static class DatosDemostracion
{
    public static async Task InicializarAsync(ApplicationDbContext db)
    {
        // Solo se cargan una vez
        if (await db.Lotes.AnyAsync(l => l.CodigoLote.StartsWith("DEMO-L")))
            return;

        await using var transaccion = await db.Database.BeginTransactionAsync();

        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var ahora = DateTime.UtcNow;

        // Sucursales
        var principal = await db.Farmacias.FirstAsync(f => f.Nombre == "Farmacia Principal");
        var norte = new Farmacia { Nombre = "Sucursal Norte", Direccion = "Av. La Paz 120", Telefono = "66-41001" };
        var sur = new Farmacia { Nombre = "Sucursal Sur", Direccion = "Calle Sucre 455", Telefono = "66-42002" };
        db.Farmacias.AddRange(norte, sur);

        // Proveedores (uno inactivo)
        var andina = new Proveedor { RazonSocial = "Distribuidora Andina (demo)", Contacto = "María Rojas", Telefono = "70000001" };
        var sanMartin = new Proveedor { RazonSocial = "Droguería San Martín (demo)", Contacto = "Luis Vargas", Telefono = "70000002" };
        var antiguo = new Proveedor { RazonSocial = "Proveedor inactivo (demo)", Activo = false };
        db.Proveedores.AddRange(andina, sanMartin, antiguo);

        // Medicamentos adicionales
        var categorias = await db.Categorias.ToDictionaryAsync(c => c.Nombre, c => c.Id);

        Medicamento Nuevo(string codigo, string nombre, string principio, string presentacion,
            string categoria, Farmacia farmacia) => new()
        {
            CodigoBarras = codigo,
            Nombre = nombre,
            PrincipioActivo = principio,
            Presentacion = presentacion,
            StockMinimo = 10,
            CategoriaId = categorias.TryGetValue(categoria, out var id) ? id : null,
            Farmacia = farmacia,
            Laboratorio = "Genérico (demostración)"
        };

        db.Medicamentos.AddRange(
            Nuevo("DEMO-MED-006", "Omeprazol 20 mg", "Omeprazol", "Cápsulas", "Gastrointestinales", norte),
            Nuevo("DEMO-MED-007", "Clotrimazol 1%", "Clotrimazol", "Crema", "Dermatológicos", sur),
            Nuevo("DEMO-MED-008", "Diclofenaco 50 mg", "Diclofenaco", "Tabletas", "Antiinflamatorios", norte));

        await db.SaveChangesAsync();

        var medicamentos = await db.Medicamentos
            .Where(m => m.CodigoBarras != null && m.CodigoBarras.StartsWith("DEMO-MED"))
            .ToDictionaryAsync(m => m.CodigoBarras!);

        // Lotes: (medicamento, código, cantidad, días para vencer, precio)
        var datos = new (string Med, string Codigo, int Cantidad, int Dias, decimal Precio)[]
        {
            ("DEMO-MED-001", "DEMO-L01", 100, 400, 0.50m), // disponible y vigente
            ("DEMO-MED-002", "DEMO-L02",  40,  20, 0.80m), // vence en menos de 30 días
            ("DEMO-MED-003", "DEMO-L03",  20,  60, 0.70m), // stock bajo
            ("DEMO-MED-004", "DEMO-L04",  30, -15, 1.20m), // vencido con existencias
            ("DEMO-MED-005", "DEMO-L05",  10, 200, 0.90m), // se agota
            ("DEMO-MED-006", "DEMO-L06",  50, 300, 1.10m),
            ("DEMO-MED-006", "DEMO-L07",  25,  75, 1.00m), // vence en menos de 90 días
            ("DEMO-MED-008", "DEMO-L08",  15,  -5, 0.60m)  // vencido y parcialmente retirado
        };
        // DEMO-MED-007 queda sin lotes: sin existencias

        var compras = new[]
        {
            new Compra { NumeroDocumento = "DEMO-C-001", Proveedor = andina, FarmaciaId = principal.Id,
                         FechaCompra = hoy.AddDays(-60), Observacion = "Compra de demostración" },
            new Compra { NumeroDocumento = "DEMO-C-002", Proveedor = sanMartin, FarmaciaId = norte.Id,
                         FechaCompra = hoy.AddDays(-30), Observacion = "Compra de demostración" }
        };

        var lotes = new Dictionary<string, Lote>();

        for (var i = 0; i < datos.Length; i++)
        {
            var d = datos[i];
            var compra = compras[i < 5 ? 0 : 1];
            var medicamento = medicamentos[d.Med];

            var detalle = new DetalleCompra
            {
                Compra = compra,
                MedicamentoId = medicamento.Id,
                Cantidad = d.Cantidad,
                PrecioUnitario = d.Precio
            };
            compra.Total += d.Cantidad * d.Precio;

            lotes[d.Codigo] = new Lote
            {
                CodigoLote = d.Codigo,
                CantidadInicial = d.Cantidad,
                CantidadActual = 0, // la suma el disparador con la ENTRADA
                FechaFabricacion = hoy.AddDays(-365),
                FechaVencimiento = hoy.AddDays(d.Dias),
                PrecioCompra = d.Precio,
                MedicamentoId = medicamento.Id,
                DetalleCompra = detalle
            };
        }

        db.Lotes.AddRange(lotes.Values);
        await db.SaveChangesAsync();

        void Mover(string lote, string tipo, int cantidad, int haceDias, string motivo) =>
            db.MovimientosInventario.Add(new MovimientoInventario
            {
                LoteId = lotes[lote].Id,
                Tipo = tipo,
                Cantidad = cantidad,
                FechaMovimiento = ahora.AddDays(-haceDias),
                Referencia = "DEMO",
                Motivo = motivo
            });

        // Primero las entradas, para que exista stock
        foreach (var d in datos)
            Mover(d.Codigo, "ENTRADA", d.Cantidad, d.Codigo is "DEMO-L06" or "DEMO-L07" or "DEMO-L08" ? 30 : 60,
                "Entrada por compra");
        await db.SaveChangesAsync();

        // Después las salidas y ajustes
        Mover("DEMO-L01", "SALIDA", 20, 9, "Venta en mostrador");
        Mover("DEMO-L02", "SALIDA", 10, 8, "Venta en mostrador");
        Mover("DEMO-L03", "SALIDA", 17, 7, "Venta en mostrador");
        Mover("DEMO-L04", "SALIDA", 12, 40, "Venta en mostrador");
        Mover("DEMO-L05", "SALIDA", 10, 5, "Venta en mostrador");
        Mover("DEMO-L06", "DEVOLUCION", 2, 4, "Devolución de cliente");
        Mover("DEMO-L06", "AJUSTE_NEGATIVO", 3, 3, "Envases dañados");
        Mover("DEMO-L07", "AJUSTE_POSITIVO", 1, 2, "Conteo físico");
        Mover("DEMO-L08", "VENCIMIENTO", 9, 1, "Retiro por vencimiento");
        await db.SaveChangesAsync();

        await transaccion.CommitAsync();
    }
}
