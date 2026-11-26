using System.Text.RegularExpressions;
using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    /// <summary>
    /// Additional services catalog: create, read, update, activate/deactivate and delete (RF-10).
    /// </summary>
    [ValidarPermiso]
    public class ServiciosController : Controller
    {
        private readonly ApplicationDBContext _context;

        public ServiciosController(ApplicationDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lists services with optional text search, category filter and status filter (LINQ).
        /// </summary>
        public async Task<IActionResult> Index(string? buscar, string? categoria, string? estado)
        {
            var consulta = _context.Servicios.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var texto = buscar.Trim();
                consulta = consulta.Where(s => s.Nombre.Contains(texto) || (s.Descripcion != null && s.Descripcion.Contains(texto)));
            }

            if (!string.IsNullOrWhiteSpace(categoria))
                consulta = consulta.Where(s => s.Categoria == categoria);

            if (estado == "activos")
                consulta = consulta.Where(s => s.Activo);
            else if (estado == "inactivos")
                consulta = consulta.Where(s => !s.Activo);

            var servicios = await consulta
                .OrderBy(s => s.Categoria)
                .ThenBy(s => s.Nombre)
                .ToListAsync();

            ViewData["Buscar"] = buscar;
            ViewData["Categoria"] = categoria;
            ViewData["Estado"] = estado;
            ViewData["Categorias"] = CategoriasServicio.Todas;
            return View(servicios);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            ViewData["Categorias"] = CategoriasServicio.Todas;
            return View(new Servicio());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Servicio servicio)
        {
            Normalizar(servicio);
            await ValidarAsync(servicio);

            if (!ModelState.IsValid)
            {
                ViewData["Categorias"] = CategoriasServicio.Todas;
                return View(servicio);
            }

            servicio.Activo = true;
            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Servicio {servicio.Nombre} creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);

            if (servicio == null)
                return NotFound();

            ViewData["Categorias"] = CategoriasServicio.Todas;
            return View(servicio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Servicio datos)
        {
            if (id != datos.IdServicio)
                return BadRequest();

            var existente = await _context.Servicios.FindAsync(id);

            if (existente == null)
                return NotFound();

            Normalizar(datos);
            await ValidarAsync(datos);

            if (!ModelState.IsValid)
            {
                ViewData["Categorias"] = CategoriasServicio.Todas;
                return View(datos);
            }

            existente.Nombre = datos.Nombre;
            existente.Categoria = datos.Categoria;
            existente.Descripcion = datos.Descripcion;
            existente.Precio = datos.Precio;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Servicio {existente.Nombre} actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Toggles the service status. Inactive services cannot be charged to a stay.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);

            if (servicio == null)
                return NotFound();

            servicio.Activo = !servicio.Activo;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Servicio {servicio.Nombre} {(servicio.Activo ? "activado" : "desactivado")} correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var servicio = await _context.Servicios.FindAsync(id);

            if (servicio == null)
                return NotFound();

            // A service already charged to a stay must be deactivated instead of deleted.
            if (await _context.Consumos.AnyAsync(c => c.IdServicio == id))
            {
                TempData["Error"] = $"No se puede eliminar {servicio.Nombre} porque ya tiene consumos registrados. Desactívelo en su lugar.";
                return RedirectToAction(nameof(Index));
            }

            _context.Servicios.Remove(servicio);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Servicio {servicio.Nombre} eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Trims text fields and turns empty optional fields into null.
        /// </summary>
        private static void Normalizar(Servicio servicio)
        {
            servicio.Nombre = servicio.Nombre?.Trim() ?? string.Empty;
            servicio.Categoria = servicio.Categoria?.Trim() ?? string.Empty;
            servicio.Descripcion = string.IsNullOrWhiteSpace(servicio.Descripcion) ? null : servicio.Descripcion.Trim();
        }

        /// <summary>
        /// Business rules: valid category, name with letters, and unique name.
        /// </summary>
        private async Task ValidarAsync(Servicio servicio)
        {
            if (!CategoriasServicio.Todas.Contains(servicio.Categoria))
                ModelState.AddModelError(nameof(servicio.Categoria), "Seleccione una categoría válida");

            if (!string.IsNullOrEmpty(servicio.Nombre) && !Regex.IsMatch(servicio.Nombre, @"^[\p{L}0-9 .,()\-]+$"))
                ModelState.AddModelError(nameof(servicio.Nombre), "Solo letras, números, espacios y . , ( ) -");

            if (!string.IsNullOrEmpty(servicio.Nombre)
                && await _context.Servicios.AnyAsync(s => s.Nombre == servicio.Nombre && s.IdServicio != servicio.IdServicio))
                ModelState.AddModelError(nameof(servicio.Nombre), "Ya existe un servicio con ese nombre");
        }
    }
}
