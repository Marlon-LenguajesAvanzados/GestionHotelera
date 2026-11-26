using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Payments (RF-13): registers payments to invoices and lists them by date range and method.
    /// When the balance reaches zero the invoice becomes "Pagada" and the check-out is allowed.
    /// </summary>
    [ValidarPermiso]
    public class PagosController : Controller
    {
        private readonly ApplicationDBContext _context;

        public PagosController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta, string? metodo)
        {
            var inicio = (desde ?? DateTime.Today.AddDays(-30)).Date;
            var fin = (hasta ?? DateTime.Today).Date;

            var consulta = _context.Pagos
                .AsNoTracking()
                .Include(p => p.Factura).ThenInclude(f => f.Estadia).ThenInclude(e => e.Reserva).ThenInclude(r => r.Huesped)
                .Where(p => p.Fecha >= inicio && p.Fecha < fin.AddDays(1));

            if (!string.IsNullOrWhiteSpace(metodo))
                consulta = consulta.Where(p => p.Metodo == metodo);

            ViewData["Desde"] = inicio.ToString("yyyy-MM-dd");
            ViewData["Hasta"] = fin.ToString("yyyy-MM-dd");
            ViewData["Metodo"] = metodo;
            return View(await consulta.OrderByDescending(p => p.Fecha).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Registrar(int idFactura)
        {
            var factura = await CargarFacturaAsync(idFactura);
            if (factura == null)
                return NotFound();

            if (factura.Estado == EstadosFactura.Pagada)
            {
                TempData["Error"] = $"La factura {factura.NumeroFactura} ya está pagada.";
                return RedirectToAction("Detalle", "Facturas", new { id = idFactura });
            }

            ViewData["Factura"] = factura;
            return View(new Pago { IdFactura = idFactura, Monto = factura.Saldo });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(Pago pago)
        {
            var factura = await _context.Facturas.Include(f => f.Pagos).FirstOrDefaultAsync(f => f.IdFactura == pago.IdFactura);
            if (factura == null)
                return NotFound();

            if (!MetodosPago.Todos.Contains(pago.Metodo))
                ModelState.AddModelError(nameof(pago.Metodo), "Seleccione un método de pago válido");

            if (pago.Monto > factura.Saldo)
                ModelState.AddModelError(nameof(pago.Monto), $"El monto no puede ser mayor al saldo ({FormatoHelper.Colones(factura.Saldo)})");

            // Card, transfer and SINPE need a voucher number.
            if (pago.Metodo != "Efectivo" && string.IsNullOrWhiteSpace(pago.Referencia))
                ModelState.AddModelError(nameof(pago.Referencia), "Indique el número de comprobante");

            if (!ModelState.IsValid)
            {
                ViewData["Factura"] = await CargarFacturaAsync(pago.IdFactura);
                return View(pago);
            }

            pago.Fecha = DateTime.Now;
            pago.IdUsuarioRegistro = User.ObtenerIdUsuario();
            pago.Referencia = string.IsNullOrWhiteSpace(pago.Referencia) ? null : pago.Referencia.Trim();
            factura.Pagos.Add(pago);

            if (factura.Saldo <= 0)
                factura.Estado = EstadosFactura.Pagada;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = factura.Estado == EstadosFactura.Pagada
                ? $"Pago registrado. La factura {factura.NumeroFactura} quedó pagada; ya puede hacer el check-out."
                : $"Pago registrado. Saldo pendiente: {FormatoHelper.Colones(factura.Saldo)}.";
            return RedirectToAction("Detalle", "Facturas", new { id = factura.IdFactura });
        }

        private Task<Factura?> CargarFacturaAsync(int idFactura)
        {
            return _context.Facturas
                .AsNoTracking()
                .Include(f => f.Pagos)
                .Include(f => f.Estadia).ThenInclude(e => e.Reserva).ThenInclude(r => r.Huesped)
                .FirstOrDefaultAsync(f => f.IdFactura == idFactura);
        }
    }
}
