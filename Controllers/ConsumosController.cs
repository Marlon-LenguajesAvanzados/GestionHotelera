using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Charges additional services to open stays (RF-11). Charges are added and removed with Ajax.
    /// </summary>
    [ValidarPermiso]
    public class ConsumosController : Controller
    {
        private readonly ApplicationDBContext _context;

        public ConsumosController(ApplicationDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Shows the open stays and, if one is selected, its charges.
        /// </summary>
        public async Task<IActionResult> Index(int? idEstadia)
        {
            var modelo = new ConsumosIndexViewModel
            {
                // Only open stays (no check-out yet) can receive charges.
                EstadiasAbiertas = await _context.Estadias
                    .AsNoTracking()
                    .Include(e => e.Reserva).ThenInclude(r => r.Huesped)
                    .Include(e => e.Reserva).ThenInclude(r => r.Habitacion)
                    .Where(e => e.FechaCheckOut == null)
                    .OrderBy(e => e.Reserva.Habitacion.Numero)
                    .ToListAsync(),

                ServiciosActivos = await _context.Servicios
                    .AsNoTracking()
                    .Where(s => s.Activo)
                    .OrderBy(s => s.Categoria).ThenBy(s => s.Nombre)
                    .ToListAsync()
            };

            if (idEstadia.HasValue)
            {
                modelo.EstadiaSeleccionada = modelo.EstadiasAbiertas.FirstOrDefault(e => e.IdEstadia == idEstadia.Value);

                if (modelo.EstadiaSeleccionada != null)
                    modelo.Consumos = await ObtenerConsumosAsync(idEstadia.Value);
            }

            return View(modelo);
        }

        /// <summary>
        /// Ajax: registers a charge and returns the refreshed list partial.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(int idEstadia, int idServicio, int cantidad)
        {
            var estadia = await _context.Estadias.FirstOrDefaultAsync(e => e.IdEstadia == idEstadia);
            if (estadia == null || estadia.FechaCheckOut != null)
                return BadRequest("La estadía no existe o ya hizo check-out.");

            if (await _context.Facturas.AnyAsync(f => f.IdEstadia == idEstadia))
                return BadRequest("Esta estadía ya tiene factura emitida; no se pueden agregar más consumos.");

            var servicio = await _context.Servicios.FirstOrDefaultAsync(s => s.IdServicio == idServicio && s.Activo);
            if (servicio == null)
                return BadRequest("Seleccione un servicio activo.");

            if (cantidad < 1 || cantidad > 100)
                return BadRequest("La cantidad debe estar entre 1 y 100.");

            _context.Consumos.Add(new Consumo
            {
                IdEstadia = idEstadia,
                IdServicio = idServicio,
                Cantidad = cantidad,
                PrecioUnitario = servicio.Precio,
                Fecha = DateTime.Now,
                IdUsuarioRegistro = User.ObtenerIdUsuario()
            });
            await _context.SaveChangesAsync();

            return PartialView("_ListaConsumos", await ObtenerConsumosAsync(idEstadia));
        }

        /// <summary>
        /// Ajax: removes a charge (only while the stay is still open).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var consumo = await _context.Consumos.Include(c => c.Estadia).FirstOrDefaultAsync(c => c.IdConsumo == id);
            if (consumo == null)
                return NotFound();

            if (consumo.Estadia.FechaCheckOut != null)
                return BadRequest("No se puede eliminar un consumo de una estadía cerrada.");

            if (await _context.Facturas.AnyAsync(f => f.IdEstadia == consumo.IdEstadia))
                return BadRequest("Esta estadía ya tiene factura emitida; no se pueden eliminar consumos.");

            var idEstadia = consumo.IdEstadia;
            _context.Consumos.Remove(consumo);
            await _context.SaveChangesAsync();

            return PartialView("_ListaConsumos", await ObtenerConsumosAsync(idEstadia));
        }

        /// <summary>
        /// LINQ query with the charges of a stay, newest first.
        /// </summary>
        private Task<List<Consumo>> ObtenerConsumosAsync(int idEstadia)
        {
            return _context.Consumos
                .AsNoTracking()
                .Include(c => c.Servicio)
                .Where(c => c.IdEstadia == idEstadia)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }
    }
}
