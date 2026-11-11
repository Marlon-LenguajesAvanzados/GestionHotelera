using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [ValidarPermiso]
    public class RolesController : Controller
    {
        private readonly ApplicationDBContext _context;

        public RolesController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var roles = await _context.Roles
                .AsNoTracking()
                .OrderBy(r => r.Nombre)
                .Select(r => new RolListadoViewModel
                {
                    IdRol = r.IdRol,
                    Nombre = r.Nombre,
                    Descripcion = r.Descripcion,
                    Activo = r.Activo,
                    CantidadUsuarios = r.UsuarioRoles.Count,
                    CantidadOpciones = r.RolOpciones.Count,
                    EsAdministrador = r.Nombre == RolesSistema.Administrador
                })
                .ToListAsync();

            return View(roles);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new RolFormViewModel();
            await CargarOpcionesAsync(modelo);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(RolFormViewModel modelo)
        {
            var nombre = modelo.Nombre?.Trim() ?? string.Empty;

            if (!modelo.OpcionesSeleccionadas.Any())
                ModelState.AddModelError(nameof(modelo.OpcionesSeleccionadas), "Seleccione al menos una opción");

            if (!string.IsNullOrEmpty(nombre) && await _context.Roles.AnyAsync(r => r.Nombre == nombre))
                ModelState.AddModelError(nameof(modelo.Nombre), "Ya existe un rol con ese nombre");

            if (!ModelState.IsValid)
            {
                await CargarOpcionesAsync(modelo);
                return View(modelo);
            }

            var opcionesValidas = await ObtenerOpcionesValidasAsync(modelo.OpcionesSeleccionadas);

            var rol = new Rol
            {
                Nombre = nombre,
                Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim(),
                Activo = modelo.Activo,
                RolOpciones = opcionesValidas.Select(idOpcion => new RolOpcionMenu { IdOpcionMenu = idOpcion }).ToList()
            };

            _context.Roles.Add(rol);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Rol {rol.Nombre} creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var rol = await _context.Roles
                .AsNoTracking()
                .Include(r => r.RolOpciones)
                .FirstOrDefaultAsync(r => r.IdRol == id);

            if (rol == null)
                return NotFound();

            var modelo = new RolFormViewModel
            {
                IdRol = rol.IdRol,
                Nombre = rol.Nombre,
                Descripcion = rol.Descripcion,
                Activo = rol.Activo,
                EsAdministrador = rol.Nombre == RolesSistema.Administrador,
                OpcionesSeleccionadas = rol.RolOpciones.Select(ro => ro.IdOpcionMenu).ToList()
            };

            await CargarOpcionesAsync(modelo);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, RolFormViewModel modelo)
        {
            if (id != modelo.IdRol)
                return BadRequest();

            var rol = await _context.Roles
                .Include(r => r.RolOpciones)
                .FirstOrDefaultAsync(r => r.IdRol == id);

            if (rol == null)
                return NotFound();

            var esAdministrador = rol.Nombre == RolesSistema.Administrador;
            var nombre = modelo.Nombre?.Trim() ?? string.Empty;
            modelo.EsAdministrador = esAdministrador;

            if (esAdministrador)
            {
                modelo.Nombre = rol.Nombre;
                modelo.Activo = true;
                ModelState.Remove(nameof(modelo.Nombre));
                ModelState.Remove(nameof(modelo.Activo));
            }
            else
            {
                if (!modelo.OpcionesSeleccionadas.Any())
                    ModelState.AddModelError(nameof(modelo.OpcionesSeleccionadas), "Seleccione al menos una opción");

                if (!string.IsNullOrEmpty(nombre) && await _context.Roles.AnyAsync(r => r.Nombre == nombre && r.IdRol != id))
                    ModelState.AddModelError(nameof(modelo.Nombre), "Ya existe un rol con ese nombre");
            }

            if (!ModelState.IsValid)
            {
                await CargarOpcionesAsync(modelo);
                return View(modelo);
            }

            rol.Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim();

            if (!esAdministrador)
            {
                rol.Nombre = nombre;
                rol.Activo = modelo.Activo;

                var opcionesValidas = await ObtenerOpcionesValidasAsync(modelo.OpcionesSeleccionadas);
                var opcionesActuales = rol.RolOpciones.Select(ro => ro.IdOpcionMenu).ToList();

                var opcionesQuitar = rol.RolOpciones
                    .Where(ro => !opcionesValidas.Contains(ro.IdOpcionMenu))
                    .ToList();
                _context.RolOpcionesMenu.RemoveRange(opcionesQuitar);

                foreach (var idOpcion in opcionesValidas.Where(idOpcion => !opcionesActuales.Contains(idOpcion)))
                {
                    rol.RolOpciones.Add(new RolOpcionMenu { IdOpcionMenu = idOpcion });
                }
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Rol {rol.Nombre} actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var rol = await _context.Roles.FindAsync(id);

            if (rol == null)
                return NotFound();

            if (rol.Nombre == RolesSistema.Administrador)
            {
                TempData["Error"] = "El rol Administrador no se puede desactivar.";
                return RedirectToAction(nameof(Index));
            }

            rol.Activo = !rol.Activo;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = rol.Activo
                ? $"Rol {rol.Nombre} activado correctamente."
                : $"Rol {rol.Nombre} desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarOpcionesAsync(RolFormViewModel modelo)
        {
            modelo.OpcionesDisponibles = await _context.OpcionesMenu
                .AsNoTracking()
                .Where(o => o.Activo)
                .OrderBy(o => o.Orden)
                .ToListAsync();
        }

        private async Task<List<int>> ObtenerOpcionesValidasAsync(List<int> opcionesSeleccionadas)
        {
            return await _context.OpcionesMenu
                .Where(o => o.Activo && opcionesSeleccionadas.Contains(o.IdOpcionMenu))
                .Select(o => o.IdOpcionMenu)
                .ToListAsync();
        }
    }
}