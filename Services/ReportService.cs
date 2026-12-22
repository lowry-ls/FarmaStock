using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Actividad04Middleware.Data;

namespace Actividad04Middleware.Services;

public record ProductoDto(string Nombre, string Categoria, decimal Precio, int Stock)
{
    public decimal Valor => Precio * Stock;
}

public interface IReportService
{
    Task<List<ProductoDto>> ObtenerProductosAsync();
    byte[] GenerarExcelProductos(List<ProductoDto> productos);
    byte[] GenerarPdfProductos(List<ProductoDto> productos);
}

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context) => _context = context;

    public async Task<List<ProductoDto>> ObtenerProductosAsync()
    {
        // Consulta de solo lectura: sin seguimiento de cambios
        var datos = await _context.Medicamentos
            .AsNoTracking()
            .OrderBy(m => m.Nombre)
            .Select(m => new
            {
                m.Nombre,
                Categoria = m.Categoria != null ? m.Categoria.Nombre : "Sin categoría",
                Stock = m.Lotes.Sum(l => l.CantidadActual),
                Comprado = m.Lotes.Sum(l => l.CantidadInicial),
                Costo = m.Lotes.Sum(l => l.CantidadInicial * l.PrecioCompra)
            })
            .ToListAsync();

        // Precio = costo promedio ponderado de compra
        return datos.Select(d => new ProductoDto(
            d.Nombre,
            d.Categoria,
            d.Comprado == 0 ? 0m : Math.Round(d.Costo / d.Comprado, 2),
            d.Stock)).ToList();
    }

    public byte[] GenerarExcelProductos(List<ProductoDto> productos)
    {
        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Inventario");

        string[] titulos = { "Nombre", "Categoría", "Precio (Bs)", "Stock", "Valor (Bs)" };
        for (var c = 0; c < titulos.Length; c++)
            hoja.Cell(1, c + 1).Value = titulos[c];

        for (var i = 0; i < productos.Count; i++)
        {
            var p = productos[i];
            hoja.Cell(i + 2, 1).Value = p.Nombre;
            hoja.Cell(i + 2, 2).Value = p.Categoria;
            hoja.Cell(i + 2, 3).Value = p.Precio;
            hoja.Cell(i + 2, 4).Value = p.Stock;
            hoja.Cell(i + 2, 5).Value = p.Valor;
        }

        var total = productos.Count + 2;
        hoja.Cell(total, 1).Value = "TOTAL";
        hoja.Cell(total, 4).Value = productos.Sum(p => p.Stock);
        hoja.Cell(total, 5).Value = productos.Sum(p => p.Valor);
        hoja.Row(total).Style.Font.Bold = true;

        var encabezado = hoja.Range("A1:E1");
        encabezado.Style.Font.Bold = true;
        encabezado.Style.Font.FontColor = XLColor.White;
        encabezado.Style.Fill.BackgroundColor = XLColor.FromHtml("#2572A9");
        hoja.Column(3).Style.NumberFormat.Format = "#,##0.00";
        hoja.Column(5).Style.NumberFormat.Format = "#,##0.00";
        hoja.SheetView.FreezeRows(1);
        hoja.Columns().AdjustToContents();

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return memoria.ToArray();
    }

    public byte[] GenerarPdfProductos(List<ProductoDto> productos)
    {
        static IContainer Celda(IContainer c) =>
            c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(t => t.FontSize(10));

                page.Header().PaddingBottom(12).Row(fila =>
                {
                    // Logotipo
                    fila.ConstantItem(40).Height(40).Background("#198754")
                        .AlignCenter().AlignMiddle()
                        .Text("+").FontSize(26).Bold().FontColor(Colors.White);
                    fila.RelativeItem().PaddingLeft(10).Column(col =>
                    {
                        col.Item().Text("Reporte de Inventario - FarmaStock")
                            .FontSize(18).SemiBold().FontColor("#2572A9");
                        col.Item().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}");
                    });
                });

                page.Content().Table(tabla =>
                {
                    tabla.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3);
                        c.RelativeColumn(2);
                        c.ConstantColumn(70);
                        c.ConstantColumn(50);
                        c.ConstantColumn(75);
                    });

                    tabla.Header(h =>
                    {
                        h.Cell().Element(Celda).Text("Producto").Bold();
                        h.Cell().Element(Celda).Text("Categoría").Bold();
                        h.Cell().Element(Celda).AlignRight().Text("Precio (Bs)").Bold();
                        h.Cell().Element(Celda).AlignRight().Text("Stock").Bold();
                        h.Cell().Element(Celda).AlignRight().Text("Valor (Bs)").Bold();
                    });

                    foreach (var p in productos)
                    {
                        tabla.Cell().Element(Celda).Text(p.Nombre);
                        tabla.Cell().Element(Celda).Text(p.Categoria);
                        tabla.Cell().Element(Celda).AlignRight().Text(p.Precio.ToString("N2"));
                        tabla.Cell().Element(Celda).AlignRight().Text(p.Stock.ToString());
                        tabla.Cell().Element(Celda).AlignRight().Text(p.Valor.ToString("N2"));
                    }

                    tabla.Cell().ColumnSpan(3).Element(Celda).Text("TOTAL").Bold();
                    tabla.Cell().Element(Celda).AlignRight().Text(productos.Sum(p => p.Stock).ToString()).Bold();
                    tabla.Cell().Element(Celda).AlignRight().Text(productos.Sum(p => p.Valor).ToString("N2")).Bold();
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Página ");
                    t.CurrentPageNumber();
                    t.Span(" de ");
                    t.TotalPages();
                });
            });
        }).GeneratePdf();
    }
}
