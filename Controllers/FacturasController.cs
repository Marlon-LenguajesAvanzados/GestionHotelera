using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Invoices (RF-12): lists invoices, previews and issues the invoice of an open stay
    /// using the WCF billing service, and shows the invoice detail.
    /// </summary>
    [ValidarPermiso]
    public class FacturasController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly IFacturacionService _facturacion;

        public FacturasController(ApplicationDBContext context, IFacturacionService facturacion)
        {
            _context = context;
            _facturacion = facturacion;
        }

        /// <summary>
        /// Invoice list with status filter, plus open stays still without invoice.
        /// </summary>
        public async Task<IActionResult> Index(string? estado)
        {
            var consulta = _context.Facturas
                .AsNoTracking()
                .Include(f => f.Pagos)
                .Include(f => f.Estadia).ThenInclude(e => e.Reserva).ThenInclude(r => r.Huesped)
                .Include(f => f.Estadia).ThenInclude(e => e.Reserva).ThenInclude(r => r.Habitacion)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(estado))
                consulta = consulta.Where(f => f.Estado == estado);

            ViewData["Estado"] = estado;
            ViewData["SinFactura"] = await _context.Estadias
                .AsNoTracking()
                .Include(e => e.Reserva).ThenInclude(r => r.Huesped)
                .Include(e => e.Reserva).ThenInclude(r => r.Habitacion)
                .Where(e => e.FechaCheckOut == null && !_context.Facturas.Any(f => f.IdEstadia == e.IdEstadia))
                .OrderBy(e => e.Reserva.Habitacion.Numero)
                .ToListAsync();

            return View(await consulta.OrderByDescending(f => f.FechaEmision).ToListAsync());
        }

        /// <summary>
        /// Preview of the invoice calculated by the WCF service.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Generar(int idEstadia)
        {
            var existente = await _context.Facturas.FirstOrDefaultAsync(f => f.IdEstadia == idEstadia);
            if (existente != null)
                return RedirectToAction(nameof(Detalle), new { id = existente.IdFactura });

            var calculo = _facturacion.CalcularFactura(idEstadia);
            if (!calculo.Exito)
            {
                TempData["Error"] = calculo.Mensaje;
                return RedirectToAction(nameof(Index));
            }

            return View(calculo);
        }

        /// <summary>
        /// Issues (saves) the invoice. Amounts are recalculated by the service, never taken from the form.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Generar(int idEstadia, bool confirmar)
        {
            var estadia = await _context.Estadias.FirstOrDefaultAsync(e => e.IdEstadia == idEstadia);
            if (estadia == null || estadia.FechaCheckOut != null)
            {
                TempData["Error"] = "Solo se puede facturar una estadía abierta.";
                return RedirectToAction(nameof(Index));
            }

            if (await _context.Facturas.AnyAsync(f => f.IdEstadia == idEstadia))
            {
                TempData["Error"] = "Esta estadía ya tiene factura.";
                return RedirectToAction(nameof(Index));
            }

            var calculo = _facturacion.CalcularFactura(idEstadia);

            var factura = new Factura
            {
                IdEstadia = idEstadia,
                FechaEmision = DateTime.Now,
                Noches = calculo.Noches,
                TarifaNoche = calculo.TarifaNoche,
                SubtotalHospedaje = calculo.SubtotalHospedaje,
                SubtotalConsumos = calculo.SubtotalConsumos,
                Impuesto = calculo.Impuesto,
                Total = calculo.Total,
                Estado = EstadosFactura.Pendiente,
                IdUsuarioEmision = User.ObtenerIdUsuario(),
                NumeroFactura = "TEMP-" + Guid.NewGuid().ToString("N")[..10]
            };

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            // Consecutive number based on the generated id, e.g. F-000001.
            factura.NumeroFactura = $"F-{factura.IdFactura:D6}";
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Factura {factura.NumeroFactura} emitida por {FormatoHelper.Colones(factura.Total)}.";
            return RedirectToAction(nameof(Detalle), new { id = factura.IdFactura });
        }

        /// <summary>
        /// Invoice detail with its consumption lines and payments.
        /// </summary>
        public async Task<IActionResult> Detalle(int id)
        {
            var factura = await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Pagos)
                .Include(f => f.Estadia).ThenInclude(e => e.Reserva).ThenInclude(r => r.Huesped)
                .Include(f => f.Estadia).ThenInclude(e => e.Reserva).ThenInclude(r => r.Habitacion)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
                return NotFound();

            ViewData["Consumos"] = await _context.Consumos
                .AsNoTracking()
                .Include(c => c.Servicio)
                .Where(c => c.IdEstadia == factura.IdEstadia)
                .OrderBy(c => c.Fecha)
                .ToListAsync();

            return View(factura);
        }
    }
}
