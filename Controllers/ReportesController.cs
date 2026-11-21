using GestionHotelera.Helpers;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Management reports built with LINQ: occupancy (RF-14) and income (RF-15) by date range.
    /// </summary>
    [ValidarPermiso]
    public class ReportesController : Controller
    {
        private readonly ApplicationDBContext _context;

        public ReportesController(ApplicationDBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Occupancy: occupied nights vs available nights, grouped by room type.
        /// </summary>
        public async Task<IActionResult> Ocupacion(DateTime? desde, DateTime? hasta)
        {
            var (inicio, fin) = Rango(desde, hasta);
            if (fin < inicio)
            {
                TempData["Error"] = "La fecha final no puede ser menor a la inicial.";
                (inicio, fin) = Rango(null, null);
            }
            var finExclusivo = fin.AddDays(1);
            var dias = (finExclusivo - inicio).Days;

            var totalHabitaciones = await _context.Habitaciones.CountAsync(h => h.Activo);

            // Reservations that overlap the range (cancelled ones excluded).
            var reservas = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Habitacion).ThenInclude(h => h.TipoHabitacion)
                .Where(r => r.Estado != EstadosReserva.Cancelada
                    && r.FechaEntrada < finExclusivo && r.FechaSalida > inicio)
                .ToListAsync();

            // Nights of each reservation that fall inside the range.
            var filas = reservas
                .Select(r => new
                {
                    Tipo = r.Habitacion.TipoHabitacion.Nombre,
                    r.TarifaNoche,
                    Noches = ((r.FechaSalida < finExclusivo ? r.FechaSalida : finExclusivo)
                            - (r.FechaEntrada > inicio ? r.FechaEntrada : inicio)).Days
                })
                .GroupBy(x => x.Tipo)
                .Select(g => new FilaOcupacionTipo
                {
                    Tipo = g.Key,
                    Reservas = g.Count(),
                    Noches = g.Sum(x => x.Noches),
                    Hospedaje = g.Sum(x => x.Noches * x.TarifaNoche)
                })
                .OrderByDescending(f => f.Noches)
                .ToList();

            return View(new ReporteOcupacionViewModel
            {
                Desde = inicio,
                Hasta = fin,
                TotalHabitaciones = totalHabitaciones,
                NochesDisponibles = totalHabitaciones * dias,
                NochesOcupadas = filas.Sum(f => f.Noches),
                PorTipo = filas
            });
        }

        /// <summary>
        /// Income: collected payments by method, invoiced amounts by concept and top services.
        /// </summary>
        public async Task<IActionResult> Ingresos(DateTime? desde, DateTime? hasta)
        {
            var (inicio, fin) = Rango(desde, hasta);
            if (fin < inicio)
            {
                TempData["Error"] = "La fecha final no puede ser menor a la inicial.";
                (inicio, fin) = Rango(null, null);
            }
            var finExclusivo = fin.AddDays(1);

            var pagos = _context.Pagos.AsNoTracking().Where(p => p.Fecha >= inicio && p.Fecha < finExclusivo);
            var facturas = _context.Facturas.AsNoTracking().Include(f => f.Pagos).Where(f => f.FechaEmision >= inicio && f.FechaEmision < finExclusivo);
            var listaFacturas = await facturas.ToListAsync();

            var modelo = new ReporteIngresosViewModel
            {
                Desde = inicio,
                Hasta = fin,
                TotalCobrado = await pagos.SumAsync(p => (decimal?)p.Monto) ?? 0,
                TotalFacturado = listaFacturas.Sum(f => f.Total),
                Hospedaje = listaFacturas.Sum(f => f.SubtotalHospedaje),
                Consumos = listaFacturas.Sum(f => f.SubtotalConsumos),
                Impuestos = listaFacturas.Sum(f => f.Impuesto),
                PendienteCobro = listaFacturas.Sum(f => f.Saldo),

                PorMetodo = await pagos
                    .GroupBy(p => p.Metodo)
                    .Select(g => new FilaTotal { Nombre = g.Key, Cantidad = g.Count(), Monto = g.Sum(p => p.Monto) })
                    .OrderByDescending(f => f.Monto)
                    .ToListAsync(),

                PorServicio = await _context.Consumos
                    .AsNoTracking()
                    .Where(c => c.Fecha >= inicio && c.Fecha < finExclusivo)
                    .GroupBy(c => c.Servicio.Nombre)
                    .Select(g => new FilaTotal { Nombre = g.Key, Cantidad = g.Sum(c => c.Cantidad), Monto = g.Sum(c => c.Cantidad * c.PrecioUnitario) })
                    .OrderByDescending(f => f.Monto)
                    .ToListAsync()
            };

            return View(modelo);
        }

        /// <summary>Default range: first day of the current month to today.</summary>
        private static (DateTime, DateTime) Rango(DateTime? desde, DateTime? hasta)
        {
            var hoy = DateTime.Today;
            return ((desde ?? new DateTime(hoy.Year, hoy.Month, 1)).Date, (hasta ?? hoy).Date);
        }
    }
}
