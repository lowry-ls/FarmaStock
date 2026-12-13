namespace Actividad04Middleware.ViewModels;

public class ReporteInventarioViewModel
{
    public int TotalMedicamentos { get; set; }
    public int TotalUnidades { get; set; }
    public int TotalLotes { get; set; }
    public int LotesPorVencer { get; set; }
    public int LotesVencidos { get; set; }

    public List<MedicamentoStockReporteViewModel> MedicamentosBajoStock { get; set; } = [];
    public List<LoteReporteViewModel> LotesPorVencerDetalle { get; set; } = [];
    public List<LoteReporteViewModel> LotesVencidosDetalle { get; set; } = [];
    public List<MovimientoReporteViewModel> MovimientosRecientes { get; set; } = [];
}

public class MedicamentoStockReporteViewModel
{
    public string Nombre { get; set; } = "";
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
}

public class LoteReporteViewModel
{
    public string Medicamento { get; set; } = "";
    public string CodigoLote { get; set; } = "";
    public int CantidadActual { get; set; }
    public DateOnly FechaVencimiento { get; set; }
}

public class MovimientoReporteViewModel
{
    public string Medicamento { get; set; } = "";
    public string CodigoLote { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int Cantidad { get; set; }
    public DateTime FechaMovimiento { get; set; }
}
