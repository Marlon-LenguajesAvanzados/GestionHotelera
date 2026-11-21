using System.Text.RegularExpressions;
using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Guest management: create, read, update, activate/deactivate, delete (RF-08)
    /// and the stay history of each guest (RF-09).
    /// </summary>
    [ValidarPermiso]
    public class HuespedesController : Controller
    {
        private const string FiltroActivos = "activos";
        private const string FiltroInactivos = "inactivos";

        private readonly ApplicationDBContext _context;

        public HuespedesController(ApplicationDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lists guests, optionally filtered by text (name, last name or ID number) and by status.
        /// </summary>
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var consulta = _context.Huespedes.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();
                consulta = consulta.Where(h => h.Nombre.Contains(texto)
                    || h.Apellidos.Contains(texto)
                    || h.Identificacion.Contains(texto));
            }

            if (estado == FiltroActivos)
                consulta = consulta.Where(h => h.Activo);
            else if (estado == FiltroInactivos)
                consulta = consulta.Where(h => !h.Activo);

            var huespedes = await consulta
                .OrderBy(h => h.Nombre)
                .ThenBy(h => h.Apellidos)
                .ToListAsync();

            ViewData["Buscar"] = buscar;
            ViewData["Estado"] = estado;
            return View(huespedes);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            CargarTiposIdentificacion();
            return View(new Huesped());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("TipoIdentificacion,Identificacion,Nombre,Apellidos,Telefono,Correo,Nacionalidad")] Huesped huesped)
        {
            NormalizarDatos(huesped);
            await ValidarHuespedAsync(huesped);

            if (!ModelState.IsValid)
            {
                CargarTiposIdentificacion();
                return View(huesped);
            }

            huesped.FechaRegistro = DateTime.Now;
            huesped.Activo = true;

            _context.Huespedes.Add(huesped);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Huésped {huesped.NombreCompleto} registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var huesped = await _context.Huespedes.FindAsync(id);

            if (huesped == null)
                return NotFound();

            CargarTiposIdentificacion();
            return View(huesped);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdHuesped,TipoIdentificacion,Identificacion,Nombre,Apellidos,Telefono,Correo,Nacionalidad")] Huesped datos)
        {
            if (id != datos.IdHuesped)
                return NotFound();

            var existente = await _context.Huespedes.FindAsync(id);

            if (existente == null)
                return NotFound();

            NormalizarDatos(datos);
            await ValidarHuespedAsync(datos);

            if (!ModelState.IsValid)
            {
                CargarTiposIdentificacion();
                return View(datos);
            }

            // Only editable fields are copied; registration date and status are kept.
            existente.TipoIdentificacion = datos.TipoIdentificacion;
            existente.Identificacion = datos.Identificacion;
            existente.Nombre = datos.Nombre;
            existente.Apellidos = datos.Apellidos;
            existente.Telefono = datos.Telefono;
            existente.Correo = datos.Correo;
            existente.Nacionalidad = datos.Nacionalidad;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Huésped {existente.NombreCompleto} actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Toggles the guest status. A guest with an active reservation cannot be deactivated.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var huesped = await _context.Huespedes.FindAsync(id);

            if (huesped == null)
                return NotFound();

            if (huesped.Activo && await TieneReservaActivaAsync(id))
            {
                TempData["Error"] = $"No se puede desactivar a {huesped.NombreCompleto} porque tiene una reserva confirmada o en curso.";
                return RedirectToAction(nameof(Index));
            }

            huesped.Activo = !huesped.Activo;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = huesped.Activo
                ? $"Huésped {huesped.NombreCompleto} activado correctamente."
                : $"Huésped {huesped.NombreCompleto} desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Deletes a guest only when it has no reservations, so history is never lost.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var huesped = await _context.Huespedes.FindAsync(id);

            if (huesped == null)
                return NotFound();

            if (await _context.Reservas.AnyAsync(r => r.IdHuesped == id))
            {
                TempData["Error"] = $"No se puede eliminar a {huesped.NombreCompleto} porque tiene reservas registradas. Puede desactivarlo.";
                return RedirectToAction(nameof(Index));
            }

            _context.Huespedes.Remove(huesped);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Huésped {huesped.NombreCompleto} eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Shows every reservation of the guest together with its stay (check-in / check-out), if any.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Historial(int id)
        {
            var huesped = await _context.Huespedes.AsNoTracking().FirstOrDefaultAsync(h => h.IdHuesped == id);

            if (huesped == null)
                return NotFound();

            var reservas = await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Habitacion)
                    .ThenInclude(h => h.TipoHabitacion)
                .Where(r => r.IdHuesped == id)
                .OrderByDescending(r => r.FechaEntrada)
                .ToListAsync();

            var estadias = await _context.Estadias
                .AsNoTracking()
                .Where(e => e.Reserva.IdHuesped == id)
                .ToDictionaryAsync(e => e.IdReserva);

            var modelo = new HistorialHuespedViewModel
            {
                Huesped = huesped,
                Registros = reservas
                    .Select(r => new HistorialRegistro
                    {
                        Reserva = r,
                        Estadia = estadias.GetValueOrDefault(r.IdReserva)
                    })
                    .ToList()
            };

            return View(modelo);
        }

        private async Task<bool> TieneReservaActivaAsync(int idHuesped)
        {
            return await _context.Reservas
                .AnyAsync(r => r.IdHuesped == idHuesped && EstadosReserva.Activas.Contains(r.Estado));
        }

        /// <summary>
        /// Trims text fields and turns empty optional fields into null.
        /// </summary>
        private static void NormalizarDatos(Huesped huesped)
        {
            huesped.Identificacion = huesped.Identificacion?.Trim().ToUpperInvariant() ?? string.Empty;
            huesped.Nombre = huesped.Nombre?.Trim() ?? string.Empty;
            huesped.Apellidos = huesped.Apellidos?.Trim() ?? string.Empty;
            huesped.Telefono = string.IsNullOrWhiteSpace(huesped.Telefono) ? null : huesped.Telefono.Trim();
            huesped.Correo = string.IsNullOrWhiteSpace(huesped.Correo) ? null : huesped.Correo.Trim().ToLowerInvariant();
            huesped.Nacionalidad = string.IsNullOrWhiteSpace(huesped.Nacionalidad) ? null : huesped.Nacionalidad.Trim();
        }

        /// <summary>
        /// Business rules not covered by data annotations: valid ID type, ID format and unique ID.
        /// </summary>
        private async Task ValidarHuespedAsync(Huesped huesped)
        {
            if (!TiposIdentificacion.Todos.Contains(huesped.TipoIdentificacion))
                ModelState.AddModelError(nameof(huesped.TipoIdentificacion), "Seleccione un tipo de identificación válido");

            // Costa Rican ID card: 9 digits. DIMEX: 11 or 12 digits.
            if (huesped.TipoIdentificacion == TiposIdentificacion.Cedula
                && !(huesped.Identificacion.Length == 9 && huesped.Identificacion.All(char.IsDigit)))
                ModelState.AddModelError(nameof(huesped.Identificacion), "La cédula debe tener 9 dígitos, sin guiones");

            if (huesped.TipoIdentificacion == TiposIdentificacion.Dimex
                && !(huesped.Identificacion.Length is 11 or 12 && huesped.Identificacion.All(char.IsDigit)))
                ModelState.AddModelError(nameof(huesped.Identificacion), "El DIMEX debe tener 11 o 12 dígitos");

            // Names and nationality: letters (with accents) and spaces only, required.
            ValidarSoloLetras(huesped.Nombre, nameof(huesped.Nombre), "El nombre");
            ValidarSoloLetras(huesped.Apellidos, nameof(huesped.Apellidos), "Los apellidos");
            ValidarSoloLetras(huesped.Nacionalidad, nameof(huesped.Nacionalidad), "La nacionalidad");

            // Phone: required, digits with optional +, spaces or hyphens, 8 to 15 digits.
            if (string.IsNullOrWhiteSpace(huesped.Telefono))
                ModelState.AddModelError(nameof(huesped.Telefono), "El teléfono es obligatorio");
            else if (!Regex.IsMatch(huesped.Telefono, @"^\+?[0-9][0-9 \-]*$")
                     || huesped.Telefono.Count(char.IsDigit) is < 8 or > 15)
                ModelState.AddModelError(nameof(huesped.Telefono), "Solo números (8 a 15 dígitos), puede llevar + y guiones");

            // Email: required.
            if (string.IsNullOrWhiteSpace(huesped.Correo))
                ModelState.AddModelError(nameof(huesped.Correo), "El correo es obligatorio");

            if (!string.IsNullOrEmpty(huesped.Identificacion)
                && await _context.Huespedes.AnyAsync(h => h.Identificacion == huesped.Identificacion && h.IdHuesped != huesped.IdHuesped))
                ModelState.AddModelError(nameof(huesped.Identificacion), "Ya existe un huésped con esa identificación");
        }

        /// <summary>
        /// Adds a model error when the value is empty or contains anything other than letters and spaces.
        /// </summary>
        private void ValidarSoloLetras(string? valor, string campo, string etiqueta)
        {
            if (string.IsNullOrWhiteSpace(valor))
                ModelState.AddModelError(campo, $"{etiqueta} es obligatorio");
            else if (!Regex.IsMatch(valor, @"^[\p{L} ]+$"))
                ModelState.AddModelError(campo, $"{etiqueta} solo puede tener letras y espacios");
        }

        private void CargarTiposIdentificacion()
        {
            ViewData["TiposIdentificacion"] = TiposIdentificacion.Todos;
        }
    }
}
