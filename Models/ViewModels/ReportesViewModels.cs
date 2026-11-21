namespace GestionHotelera.Models.ViewModels
{
    /// <summary>Occupancy report (RF-14) for a date range.</summary>
    public class ReporteOcupacionViewModel
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public int TotalHabitaciones { get; set; }
        public int NochesDisponibles { get; set; }
        public int NochesOcupadas { get; set; }
        public decimal PorcentajeOcupacion => NochesDisponibles == 0 ? 0 : Math.Round(100m * NochesOcupadas / NochesDisponibles, 1);
        public List<FilaOcupacionTipo> PorTipo { get; set; } = new();
    }

    public class FilaOcupacionTipo
    {
        public string Tipo { get; set; } = string.Empty;
        public int Reservas { get; set; }
        public int Noches { get; set; }
        public decimal Hospedaje { get; set; }
    }

    /// <summary>Income report (RF-15) for a date range.</summary>
    public class ReporteIngresosViewModel
    {
        public DateTime Desde { get; set; }
        public DateTime Hasta { get; set; }
        public decimal TotalCobrado { get; set; }
        public decimal TotalFacturado { get; set; }
        public decimal Hospedaje { get; set; }
        public decimal Consumos { get; set; }
        public decimal Impuestos { get; set; }
        public decimal PendienteCobro { get; set; }
        public List<FilaTotal> PorMetodo { get; set; } = new();
        public List<FilaTotal> PorServicio { get; set; } = new();
    }

    public class FilaTotal
    {
        public string Nombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Monto { get; set; }
    }

    /// <summary>Management dashboard indicators (RF-16).</summary>
    public class DashboardViewModel
    {
        public decimal IngresosHoy { get; set; }
        public decimal IngresosMes { get; set; }
        public decimal SaldoPendiente { get; set; }
        public int FacturasPendientes { get; set; }
        public int HabitacionesOcupadas { get; set; }
        public int TotalHabitaciones { get; set; }
        public int HuespedesRegistrados { get; set; }
        public int LlegadasHoy { get; set; }
        public int SalidasHoy { get; set; }
        public List<string> Dias { get; set; } = new();
        public List<decimal> IngresosPorDia { get; set; } = new();
        public List<FilaTotal> TopServicios { get; set; } = new();
        public List<FilaTotal> OcupacionPorTipo { get; set; } = new();
    }
}
