using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Management dashboard (RF-16): income KPIs, pending invoices, occupancy and a 7-day income chart.
    /// The chart data is loaded with Ajax from the Datos action.
    /// </summary>
    [ValidarPermiso]
    public class DashboardController : Controller
    {
        private readonly ApplicationDBContext _context;

        public DashboardController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

            var pendientes = await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Pagos)
                .Where(f => f.Estado == EstadosFactura.Pendiente)
                .ToListAsync();

            var modelo = new DashboardViewModel
            {
                IngresosHoy = await _context.Pagos.Where(p => p.Fecha >= hoy).SumAsync(p => (decimal?)p.Monto) ?? 0,
                IngresosMes = await _context.Pagos.Where(p => p.Fecha >= inicioMes).SumAsync(p => (decimal?)p.Monto) ?? 0,
                FacturasPendientes = pendientes.Count,
                SaldoPendiente = pendientes.Sum(f => f.Saldo),
                TotalHabitaciones = await _context.Habitaciones.CountAsync(h => h.Activo),
                HabitacionesOcupadas = await _context.Estadias.CountAsync(e => e.FechaCheckOut == null),
                HuespedesRegistrados = await _context.Huespedes.CountAsync(),

                // Today's arrivals (confirmed reservations starting today) and departures (open stays ending today or before).
                LlegadasHoy = await _context.Reservas.CountAsync(r => r.Estado == EstadosReserva.Confirmada && r.FechaEntrada == hoy),
                SalidasHoy = await _context.Estadias.CountAsync(e => e.FechaCheckOut == null && e.Reserva.FechaSalida <= hoy),

                TopServicios = await _context.Consumos
                    .AsNoTracking()
                    .Where(c => c.Fecha >= inicioMes)
                    .GroupBy(c => c.Servicio.Nombre)
                    .Select(g => new FilaTotal { Nombre = g.Key, Cantidad = g.Sum(c => c.Cantidad), Monto = g.Sum(c => c.Cantidad * c.PrecioUnitario) })
                    .OrderByDescending(f => f.Monto)
                    .Take(5)
                    .ToListAsync()
            };

            return View(modelo);
        }

        /// <summary>
        /// Ajax (JSON): income collected per day for the last 7 days, used by the chart.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Datos()
        {
            var hoy = DateTime.Today;
            var inicio = hoy.AddDays(-6);

            var porDia = await _context.Pagos
                .AsNoTracking()
                .Where(p => p.Fecha >= inicio)
                .GroupBy(p => p.Fecha.Date)
                .Select(g => new { Dia = g.Key, Monto = g.Sum(p => p.Monto) })
                .ToListAsync();

            var dias = Enumerable.Range(0, 7).Select(i => inicio.AddDays(i)).ToList();

            return Json(new
            {
                etiquetas = dias.Select(d => d.ToString("dd/MM")),
                montos = dias.Select(d => porDia.FirstOrDefault(x => x.Dia == d)?.Monto ?? 0)
            });
        }
    }
}
