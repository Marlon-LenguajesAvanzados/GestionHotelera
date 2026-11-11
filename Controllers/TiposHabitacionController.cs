using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [ValidarPermiso]
    public class TiposHabitacionController : Controller
    {
        private readonly ApplicationDBContext _context;

        public TiposHabitacionController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tipos = await _context.TiposHabitacion
                .AsNoTracking()
                .OrderBy(t => t.TarifaNoche)
                .ToListAsync();

            return View(tipos);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new TipoHabitacion());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(TipoHabitacion tipo)
        {
            tipo.Nombre = tipo.Nombre?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(tipo.Nombre) && await _context.TiposHabitacion.AnyAsync(t => t.Nombre == tipo.Nombre))
                ModelState.AddModelError(nameof(tipo.Nombre), "Ya existe un tipo de habitación con ese nombre");

            if (!ModelState.IsValid)
                return View(tipo);

            tipo.Descripcion = string.IsNullOrWhiteSpace(tipo.Descripcion) ? null : tipo.Descripcion.Trim();

            _context.TiposHabitacion.Add(tipo);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Tipo de habitación {tipo.Nombre} creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var tipo = await _context.TiposHabitacion.FindAsync(id);

            if (tipo == null)
                return NotFound();

            return View(tipo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, TipoHabitacion tipo)
        {
            if (id != tipo.IdTipoHabitacion)
                return BadRequest();

            var existente = await _context.TiposHabitacion.FindAsync(id);

            if (existente == null)
                return NotFound();

            tipo.Nombre = tipo.Nombre?.Trim() ?? string.Empty;

            if (!string.IsNullOrEmpty(tipo.Nombre) && await _context.TiposHabitacion.AnyAsync(t => t.Nombre == tipo.Nombre && t.IdTipoHabitacion != id))
                ModelState.AddModelError(nameof(tipo.Nombre), "Ya existe un tipo de habitación con ese nombre");

            if (!ModelState.IsValid)
                return View(tipo);

            existente.Nombre = tipo.Nombre;
            existente.Descripcion = string.IsNullOrWhiteSpace(tipo.Descripcion) ? null : tipo.Descripcion.Trim();
            existente.Capacidad = tipo.Capacidad;
            existente.TarifaNoche = tipo.TarifaNoche;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Tipo de habitación {existente.Nombre} actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var tipo = await _context.TiposHabitacion.FindAsync(id);

            if (tipo == null)
                return NotFound();

            var cantidadHabitaciones = await _context.Habitaciones.CountAsync(h => h.IdTipoHabitacion == id);

            if (cantidadHabitaciones > 0)
            {
                TempData["Error"] = $"No se puede eliminar el tipo {tipo.Nombre} porque tiene {cantidadHabitaciones} habitación(es) asignada(s).";
                return RedirectToAction(nameof(Index));
            }

            _context.TiposHabitacion.Remove(tipo);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Tipo de habitación {tipo.Nombre} eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}