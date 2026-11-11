using System.Data;
using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using GestionHotelera.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [ValidarPermiso]
    public class ReservasController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ReservaService _reservaService;

        public ReservasController(ApplicationDBContext context, ReservaService reservaService)
        {
            _context = context;
            _reservaService = reservaService;
        }

        public async Task<IActionResult> Index(string? estado, DateTime? desde, DateTime? hasta, string? buscar)
        {
            var consulta = _context.Reservas
                .AsNoTracking()
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                    .ThenInclude(h => h.TipoHabitacion)
                .AsQueryable();

            if (!string.IsNullOrEmpty(estado))
                consulta = consulta.Where(r => r.Estado == estado);

            if (desde.HasValue)
                consulta = consulta.Where(r => r.FechaEntrada >= desde.Value.Date);

            if (hasta.HasValue)
                consulta = consulta.Where(r => r.FechaEntrada <= hasta.Value.Date);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();
                consulta = consulta.Where(r => r.Huesped.Nombre.Contains(texto)
                    || r.Huesped.Apellidos.Contains(texto)
                    || r.Huesped.Identificacion.Contains(texto)
                    || r.Habitacion.Numero.Contains(texto));
            }

            var modelo = new ReservasIndexViewModel
            {
                Reservas = await consulta
                    .OrderByDescending(r => r.FechaEntrada)
                    .ThenByDescending(r => r.IdReserva)
                    .ToListAsync(),

                Resumen = await _context.Reservas
                    .GroupBy(r => r.Estado)
                    .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
                    .ToDictionaryAsync(x => x.Estado, x => x.Cantidad),

                Estado = estado,
                Desde = desde,
                Hasta = hasta,
                Buscar = buscar
            };

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Disponibilidad()
        {
            await CargarTiposAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BuscarDisponibles(DateTime entrada, DateTime salida, int personas = 1, int? idTipo = null)
        {
            var modelo = new DisponibilidadViewModel
            {
                Entrada = entrada.Date,
                Salida = salida.Date,
                Personas = personas
            };

            modelo.Error = ReservaService.ValidarFechas(entrada, salida);

            if (modelo.Error == null && (personas < 1 || personas > 10))
                modelo.Error = "La cantidad de personas debe estar entre 1 y 10";

            if (modelo.Error == null)
                modelo.Habitaciones = await _reservaService.ObtenerDisponiblesAsync(modelo.Entrada, modelo.Salida, personas, idTipo);

            return PartialView("_ResultadosDisponibilidad", modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Crear(int? idHabitacion, DateTime? entrada, DateTime? salida, int? personas)
        {
            var reserva = new Reserva
            {
                IdHabitacion = idHabitacion ?? 0,
                FechaEntrada = entrada?.Date ?? DateTime.Today,
                FechaSalida = salida?.Date ?? DateTime.Today.AddDays(1),
                CantidadHuespedes = personas ?? 1
            };

            await CargarListasAsync();
            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("IdHuesped,IdHabitacion,FechaEntrada,FechaSalida,CantidadHuespedes,Observaciones")] Reserva reserva)
        {
            reserva.FechaEntrada = reserva.FechaEntrada.Date;
            reserva.FechaSalida = reserva.FechaSalida.Date;

            var habitacion = await ValidarReservaAsync(reserva);

            if (!ModelState.IsValid)
            {
                await CargarListasAsync();
                return View(reserva);
            }

            await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            if (!await _reservaService.EstaDisponibleAsync(reserva.IdHabitacion, reserva.FechaEntrada, reserva.FechaSalida))
            {
                ModelState.AddModelError(string.Empty, $"La habitación {habitacion!.Numero} ya está reservada en esas fechas. Consulte la disponibilidad.");
                await CargarListasAsync();
                return View(reserva);
            }

            reserva.TarifaNoche = habitacion!.TipoHabitacion.TarifaNoche;
            reserva.Estado = EstadosReserva.Confirmada;
            reserva.IdUsuarioRegistro = User.ObtenerIdUsuario();
            reserva.FechaRegistro = DateTime.Now;
            reserva.Observaciones = string.IsNullOrWhiteSpace(reserva.Observaciones) ? null : reserva.Observaciones.Trim();

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Mensaje"] = $"Reserva #{reserva.IdReserva:D5} creada correctamente.";
            return RedirectToAction(nameof(Detalle), new { id = reserva.IdReserva });
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var reserva = await _context.Reservas
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
                return NotFound();

            if (reserva.Estado != EstadosReserva.Confirmada)
            {
                TempData["Error"] = "Solo se pueden modificar reservas confirmadas.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            await CargarListasAsync();
            return View(reserva);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdReserva,IdHuesped,IdHabitacion,FechaEntrada,FechaSalida,CantidadHuespedes,Observaciones")] Reserva datos)
        {
            if (id != datos.IdReserva)
                return BadRequest();

            var existente = await _context.Reservas.FindAsync(id);

            if (existente == null)
                return NotFound();

            if (existente.Estado != EstadosReserva.Confirmada)
            {
                TempData["Error"] = "Solo se pueden modificar reservas confirmadas.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            datos.FechaEntrada = datos.FechaEntrada.Date;
            datos.FechaSalida = datos.FechaSalida.Date;

            var habitacion = await ValidarReservaAsync(datos);

            if (!ModelState.IsValid)
            {
                await CargarListasAsync();
                return View(datos);
            }

            await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            if (!await _reservaService.EstaDisponibleAsync(datos.IdHabitacion, datos.FechaEntrada, datos.FechaSalida, id))
            {
                ModelState.AddModelError(string.Empty, $"La habitación {habitacion!.Numero} ya está reservada en esas fechas. Consulte la disponibilidad.");
                await CargarListasAsync();
                return View(datos);
            }

            if (existente.IdHabitacion != datos.IdHabitacion)
                existente.TarifaNoche = habitacion!.TipoHabitacion.TarifaNoche;

            existente.IdHuesped = datos.IdHuesped;
            existente.IdHabitacion = datos.IdHabitacion;
            existente.FechaEntrada = datos.FechaEntrada;
            existente.FechaSalida = datos.FechaSalida;
            existente.CantidadHuespedes = datos.CantidadHuespedes;
            existente.Observaciones = string.IsNullOrWhiteSpace(datos.Observaciones) ? null : datos.Observaciones.Trim();

            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Mensaje"] = $"Reserva #{existente.IdReserva:D5} modificada correctamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id, string? motivo)
        {
            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva == null)
                return NotFound();

            if (reserva.Estado != EstadosReserva.Confirmada)
            {
                TempData["Error"] = "Solo se pueden cancelar reservas confirmadas.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            motivo = motivo?.Trim();

            if (string.IsNullOrEmpty(motivo))
            {
                TempData["Error"] = "Indique el motivo de la cancelación.";
                return RedirectToAction(nameof(Detalle), new { id });
            }

            if (motivo.Length > 300)
                motivo = motivo[..300];

            reserva.Estado = EstadosReserva.Cancelada;
            reserva.MotivoCancelacion = motivo;
            reserva.FechaCancelacion = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Reserva #{reserva.IdReserva:D5} cancelada.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var reserva = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                    .ThenInclude(h => h.TipoHabitacion)
                .Include(r => r.UsuarioRegistro)
                .FirstOrDefaultAsync(r => r.IdReserva == id);

            if (reserva == null)
                return NotFound();

            return View(reserva);
        }

        private async Task<Habitacion?> ValidarReservaAsync(Reserva reserva)
        {
            var errorFechas = ReservaService.ValidarFechas(reserva.FechaEntrada, reserva.FechaSalida);
            if (errorFechas != null)
                ModelState.AddModelError(string.Empty, errorFechas);

            if (reserva.IdHuesped > 0)
            {
                var huesped = await _context.Huespedes.FindAsync(reserva.IdHuesped);
                if (huesped == null || !huesped.Activo)
                    ModelState.AddModelError(nameof(reserva.IdHuesped), "El huésped no existe o está inactivo");
            }

            var habitacion = await _context.Habitaciones
                .Include(h => h.TipoHabitacion)
                .FirstOrDefaultAsync(h => h.IdHabitacion == reserva.IdHabitacion);

            if (reserva.IdHabitacion > 0)
            {
                if (habitacion == null || !habitacion.Activo)
                    ModelState.AddModelError(nameof(reserva.IdHabitacion), "La habitación no existe o está inactiva");
                else if (habitacion.Estado == EstadosHabitacion.Mantenimiento)
                    ModelState.AddModelError(nameof(reserva.IdHabitacion), $"La habitación {habitacion.Numero} está en mantenimiento");
                else if (reserva.CantidadHuespedes > habitacion.TipoHabitacion.Capacidad)
                    ModelState.AddModelError(nameof(reserva.CantidadHuespedes), $"La habitación {habitacion.Numero} tiene capacidad para {habitacion.TipoHabitacion.Capacidad} persona(s)");
            }

            return habitacion;
        }

        private async Task CargarTiposAsync()
        {
            var tipos = await _context.TiposHabitacion
                .AsNoTracking()
                .OrderBy(t => t.TarifaNoche)
                .ToListAsync();

            ViewData["Tipos"] = new SelectList(tipos, nameof(TipoHabitacion.IdTipoHabitacion), nameof(TipoHabitacion.Nombre));
        }

        private async Task CargarListasAsync()
        {
            var huespedes = await _context.Huespedes
                .AsNoTracking()
                .Where(h => h.Activo)
                .OrderBy(h => h.Nombre)
                .ThenBy(h => h.Apellidos)
                .ToListAsync();

            ViewData["Huespedes"] = new SelectList(
                huespedes.Select(h => new { h.IdHuesped, Texto = $"{h.NombreCompleto} — {h.TipoIdentificacion} {h.Identificacion}" }),
                "IdHuesped",
                "Texto");

            ViewData["Habitaciones"] = await _context.Habitaciones
                .AsNoTracking()
                .Include(h => h.TipoHabitacion)
                .Where(h => h.Activo && h.Estado != EstadosHabitacion.Mantenimiento)
                .OrderBy(h => h.Numero)
                .ToListAsync();
        }
    }
}