using System.Data;
using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [ValidarPermiso]
    public class EstadiasController : Controller
    {
        private readonly ApplicationDBContext _context;

        public EstadiasController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;

            var abiertas = await _context.Estadias
                .AsNoTracking()
                .Include(e => e.Reserva)
                    .ThenInclude(r => r.Huesped)
                .Include(e => e.Reserva)
                    .ThenInclude(r => r.Habitacion)
                        .ThenInclude(h => h.TipoHabitacion)
                .Where(e => e.FechaCheckOut == null)
                .OrderBy(e => e.Reserva.FechaSalida)
                .ThenBy(e => e.Reserva.Habitacion.Numero)
                .ToListAsync();

            var modelo = new EstadiasIndexViewModel
            {
                Hoy = hoy,

                Llegadas = await _context.Reservas
                    .AsNoTracking()
                    .Include(r => r.Huesped)
                    .Include(r => r.Habitacion)
                        .ThenInclude(h => h.TipoHabitacion)
                    .Where(r => r.Estado == EstadosReserva.Confirmada
                        && r.FechaEntrada <= hoy
                        && r.FechaSalida > hoy)
                    .OrderBy(r => r.Habitacion.Numero)
                    .ToListAsync(),

                Salidas = abiertas.Where(e => e.Reserva.FechaSalida <= hoy).ToList(),
                EnCasa = abiertas.Where(e => e.Reserva.FechaSalida > hoy).ToList()
            };

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> CheckIn(int id)
        {
            var reserva = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                    .ThenInclude(h => h.TipoHabitacion)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
                return NotFound();

            var error = ValidarCheckIn(reserva);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Index));
            }

            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id, string? observaciones)
        {
            await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var reserva = await _context.Reservas
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
                return NotFound();

            var error = ValidarCheckIn(reserva);

            if (error == null && await _context.Estadias.AnyAsync(e => e.IdReserva == id))
                error = $"La reserva #{id:D5} ya tiene un check-in registrado.";

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Index));
            }

            reserva.Estado = EstadosReserva.EnCurso;
            reserva.Habitacion.Estado = EstadosHabitacion.Ocupada;

            _context.Estadias.Add(new Estadia
            {
                IdReserva = reserva.IdReserva,
                FechaCheckIn = DateTime.Now,
                IdUsuarioCheckIn = User.ObtenerIdUsuario(),
                Observaciones = Recortar(observaciones)
            });

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Mensaje"] = $"Check-in realizado: {reserva.Huesped.NombreCompleto} en la habitación {reserva.Habitacion.Numero}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> CheckOut(int id)
        {
            var estadia = await _context.Estadias
                .AsNoTracking()
                .Include(e => e.UsuarioCheckIn)
                .Include(e => e.Reserva)
                    .ThenInclude(r => r.Huesped)
                .Include(e => e.Reserva)
                    .ThenInclude(r => r.Habitacion)
                        .ThenInclude(h => h.TipoHabitacion)
                .FirstOrDefaultAsync(e => e.IdEstadia == id);

            if (estadia == null)
                return NotFound();

            if (estadia.FechaCheckOut != null)
            {
                TempData["Error"] = "Esta estadía ya tiene el check-out registrado.";
                return RedirectToAction(nameof(Index));
            }

            return View(estadia);
        }

        [HttpPost, ActionName(nameof(CheckOut))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarCheckOut(int id)
        {
            await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var estadia = await _context.Estadias
                .Include(e => e.Reserva)
                    .ThenInclude(r => r.Habitacion)
                .FirstOrDefaultAsync(e => e.IdEstadia == id);

            if (estadia == null)
                return NotFound();

            if (estadia.FechaCheckOut != null || estadia.Reserva.Estado != EstadosReserva.EnCurso)
            {
                TempData["Error"] = "Esta estadía ya tiene el check-out registrado.";
                return RedirectToAction(nameof(Index));
            }

            // Billing rule (RF-12/13): check-out requires a paid invoice.
            var facturaPagada = await _context.Facturas.AnyAsync(f => f.IdEstadia == id && f.Estado == EstadosFactura.Pagada);
            if (!facturaPagada)
            {
                TempData["Error"] = "No se puede hacer check-out: primero genere la factura de la estadía y regístrele el pago completo.";
                return RedirectToAction(nameof(Index));
            }

            estadia.FechaCheckOut = DateTime.Now;
            estadia.IdUsuarioCheckOut = User.ObtenerIdUsuario();
            estadia.Reserva.Estado = EstadosReserva.Finalizada;
            estadia.Reserva.Habitacion.Estado = EstadosHabitacion.Limpieza;

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Mensaje"] = $"Check-out realizado. La habitación {estadia.Reserva.Habitacion.Numero} pasó a limpieza.";
            return RedirectToAction(nameof(Index));
        }

        private static string? ValidarCheckIn(Reserva reserva)
        {
            var hoy = DateTime.Today;
            var habitacion = reserva.Habitacion;

            if (reserva.Estado != EstadosReserva.Confirmada)
                return $"La reserva #{reserva.IdReserva:D5} está {EstadosReserva.Texto(reserva.Estado).ToLower()}. Solo se puede hacer check-in de reservas confirmadas.";

            if (reserva.FechaEntrada > hoy)
                return $"La reserva #{reserva.IdReserva:D5} inicia el {reserva.FechaEntrada:dd/MM/yyyy}. El check-in no se puede adelantar.";

            if (reserva.FechaSalida <= hoy)
                return $"La fecha de salida de la reserva #{reserva.IdReserva:D5} ya pasó. Cancélela como no presentada.";

            if (!habitacion.Activo)
                return $"La habitación {habitacion.Numero} está inactiva. Modifique la reserva para asignar otra.";

            if (habitacion.Estado == EstadosHabitacion.Ocupada)
                return $"La habitación {habitacion.Numero} sigue ocupada. Realice primero el check-out del huésped anterior.";

            if (habitacion.Estado == EstadosHabitacion.Limpieza)
                return $"La habitación {habitacion.Numero} está en limpieza. Márquela como disponible en el mapa cuando esté lista.";

            if (habitacion.Estado == EstadosHabitacion.Mantenimiento)
                return $"La habitación {habitacion.Numero} está en mantenimiento. Modifique la reserva para asignar otra.";

            return null;
        }

        private static string? Recortar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return null;

            texto = texto.Trim();
            return texto.Length > 300 ? texto[..300] : texto;
        }
    }
}