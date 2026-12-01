using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [ValidarPermiso]
    public class HabitacionesController : Controller
    {
        private readonly ApplicationDBContext _context;

        public HabitacionesController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? piso, int? idTipo, string? estado)
        {
            var consulta = _context.Habitaciones
                .AsNoTracking()
                .Include(h => h.TipoHabitacion)
                .AsQueryable();

            if (piso.HasValue)
                consulta = consulta.Where(h => h.Piso == piso.Value);

            if (idTipo.HasValue)
                consulta = consulta.Where(h => h.IdTipoHabitacion == idTipo.Value);

            if (!string.IsNullOrEmpty(estado))
                consulta = consulta.Where(h => h.Estado == estado);

            var modelo = new HabitacionesIndexViewModel
            {
                Habitaciones = await consulta
                    .OrderBy(h => h.Piso)
                    .ThenBy(h => h.Numero)
                    .ToListAsync(),

                Resumen = await _context.Habitaciones
                    .Where(h => h.Activo)
                    .GroupBy(h => h.Estado)
                    .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
                    .ToDictionaryAsync(x => x.Estado, x => x.Cantidad),

                Pisos = await _context.Habitaciones
                    .Select(h => h.Piso)
                    .Distinct()
                    .OrderBy(p => p)
                    .ToListAsync(),

                Tipos = await _context.TiposHabitacion
                    .AsNoTracking()
                    .OrderBy(t => t.TarifaNoche)
                    .ToListAsync(),

                Piso = piso,
                IdTipo = idTipo,
                Estado = estado
            };

            return View(modelo);
        }

        public async Task<IActionResult> Mapa()
        {
            var habitaciones = await _context.Habitaciones
                .AsNoTracking()
                .Include(h => h.TipoHabitacion)
                .Where(h => h.Activo)
                .OrderByDescending(h => h.Piso)
                .ThenBy(h => h.Numero)
                .ToListAsync();

            return View(habitaciones);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarDisponible(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);

            if (habitacion == null)
                return NotFound();

            if (habitacion.Estado != EstadosHabitacion.Limpieza && habitacion.Estado != EstadosHabitacion.Mantenimiento)
            {
                TempData["Error"] = $"La habitación {habitacion.Numero} no está en limpieza ni en mantenimiento.";
                return RedirectToAction(nameof(Mapa));
            }

            habitacion.Estado = EstadosHabitacion.Disponible;
            habitacion.Observaciones = null;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Habitación {habitacion.Numero} marcada como disponible.";
            return RedirectToAction(nameof(Mapa));
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarTiposAsync();
            return View(new Habitacion());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Habitacion habitacion)
        {
            habitacion.Numero = habitacion.Numero?.Trim().ToUpperInvariant() ?? string.Empty;

            await ValidarHabitacionAsync(habitacion, 0);

            if (!EstadosHabitacion.Manuales.Contains(habitacion.Estado))
                ModelState.AddModelError(nameof(habitacion.Estado), "El estado Ocupada solo se asigna con el check-in");

            if (!ModelState.IsValid)
            {
                await CargarTiposAsync();
                return View(habitacion);
            }

            habitacion.Observaciones = string.IsNullOrWhiteSpace(habitacion.Observaciones) ? null : habitacion.Observaciones.Trim();
            habitacion.Activo = true;

            _context.Habitaciones.Add(habitacion);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Habitación {habitacion.Numero} creada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);

            if (habitacion == null)
                return NotFound();

            await CargarTiposAsync();
            return View(habitacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Habitacion habitacion)
        {
            if (id != habitacion.IdHabitacion)
                return BadRequest();

            var existente = await _context.Habitaciones.FindAsync(id);

            if (existente == null)
                return NotFound();

            habitacion.Numero = habitacion.Numero?.Trim().ToUpperInvariant() ?? string.Empty;

            await ValidarHabitacionAsync(habitacion, id);

            if (existente.Estado == EstadosHabitacion.Ocupada)
            {
                habitacion.Estado = EstadosHabitacion.Ocupada;
                ModelState.Remove(nameof(habitacion.Estado));
            }
            else if (!EstadosHabitacion.Manuales.Contains(habitacion.Estado))
            {
                ModelState.AddModelError(nameof(habitacion.Estado), "El estado Ocupada solo se asigna con el check-in");
            }

            if (!ModelState.IsValid)
            {
                await CargarTiposAsync();
                return View(habitacion);
            }

            existente.Numero = habitacion.Numero;
            existente.Piso = habitacion.Piso;
            existente.IdTipoHabitacion = habitacion.IdTipoHabitacion;
            existente.Estado = habitacion.Estado;
            existente.Observaciones = string.IsNullOrWhiteSpace(habitacion.Observaciones) ? null : habitacion.Observaciones.Trim();

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Habitación {existente.Numero} actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarActivo(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);

            if (habitacion == null)
                return NotFound();

            if (habitacion.Activo && habitacion.Estado == EstadosHabitacion.Ocupada)
            {
                TempData["Error"] = $"La habitación {habitacion.Numero} está ocupada y no se puede desactivar.";
                return RedirectToAction(nameof(Index));
            }

            habitacion.Activo = !habitacion.Activo;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = habitacion.Activo
                ? $"Habitación {habitacion.Numero} activada correctamente."
                : $"Habitación {habitacion.Numero} desactivada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task ValidarHabitacionAsync(Habitacion habitacion, int idActual)
        {
            if (!string.IsNullOrEmpty(habitacion.Numero) && await _context.Habitaciones.AnyAsync(h => h.Numero == habitacion.Numero && h.IdHabitacion != idActual))
                ModelState.AddModelError(nameof(habitacion.Numero), "Ya existe una habitación con ese número");

            if (habitacion.IdTipoHabitacion > 0 && !await _context.TiposHabitacion.AnyAsync(t => t.IdTipoHabitacion == habitacion.IdTipoHabitacion))
                ModelState.AddModelError(nameof(habitacion.IdTipoHabitacion), "El tipo de habitación no existe");
        }

        private async Task CargarTiposAsync()
        {
            var tipos = await _context.TiposHabitacion
                .AsNoTracking()
                .OrderBy(t => t.TarifaNoche)
                .ToListAsync();

            ViewData["Tipos"] = new SelectList(tipos, nameof(TipoHabitacion.IdTipoHabitacion), nameof(TipoHabitacion.Nombre));
        }
    }
}