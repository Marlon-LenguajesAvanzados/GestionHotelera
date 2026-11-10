using System.Security.Claims;
using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [Authorize(Roles = RolesSistema.Administrador)]
    public class UsuariosController : Controller
    {
        private readonly ApplicationDBContext _context;

        public UsuariosController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _context.Usuarios
                .AsNoTracking()
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(u => u.NombreUsuario.Contains(buscar) || u.NombreCompleto.Contains(buscar));
            }

            var usuarios = await consulta
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();

            ViewData["Buscar"] = buscar;
            ViewData["IdUsuarioActual"] = ObtenerIdUsuarioActual();
            return View(usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new UsuarioFormViewModel();
            await CargarRolesAsync(modelo);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(UsuarioFormViewModel modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.Contrasena))
                ModelState.AddModelError(nameof(modelo.Contrasena), "La contraseña es obligatoria");

            if (!modelo.RolesSeleccionados.Any())
                ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "Seleccione al menos un rol");

            if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario == modelo.NombreUsuario))
                ModelState.AddModelError(nameof(modelo.NombreUsuario), "Ya existe un usuario con ese nombre");

            if (!ModelState.IsValid)
            {
                await CargarRolesAsync(modelo);
                return View(modelo);
            }

            var rolesValidos = await ObtenerRolesValidosAsync(modelo.RolesSeleccionados);

            var usuario = new Usuario
            {
                NombreUsuario = modelo.NombreUsuario,
                NombreCompleto = modelo.NombreCompleto.Trim(),
                Correo = string.IsNullOrWhiteSpace(modelo.Correo) ? null : modelo.Correo.Trim(),
                ContrasenaHash = PasswordHelper.Cifrar(modelo.Contrasena!),
                Activo = modelo.Activo,
                FechaCreacion = DateTime.Now,
                UsuarioRoles = rolesValidos.Select(idRol => new UsuarioRol { IdRol = idRol }).ToList()
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Usuario {usuario.NombreUsuario} creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .Include(u => u.UsuarioRoles)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            var modelo = new UsuarioFormViewModel
            {
                IdUsuario = usuario.IdUsuario,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Correo,
                Activo = usuario.Activo,
                RolesSeleccionados = usuario.UsuarioRoles.Select(ur => ur.IdRol).ToList()
            };

            await CargarRolesAsync(modelo);
            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, UsuarioFormViewModel modelo)
        {
            if (id != modelo.IdUsuario)
                return BadRequest();

            var usuario = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                .FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            if (!modelo.RolesSeleccionados.Any())
                ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "Seleccione al menos un rol");

            if (await _context.Usuarios.AnyAsync(u => u.NombreUsuario == modelo.NombreUsuario && u.IdUsuario != id))
                ModelState.AddModelError(nameof(modelo.NombreUsuario), "Ya existe un usuario con ese nombre");

            if (id == ObtenerIdUsuarioActual())
            {
                if (!modelo.Activo)
                    ModelState.AddModelError(nameof(modelo.Activo), "No puede desactivar su propio usuario");

                var idRolAdministrador = await _context.Roles
                    .Where(r => r.Nombre == RolesSistema.Administrador)
                    .Select(r => r.IdRol)
                    .FirstOrDefaultAsync();

                if (!modelo.RolesSeleccionados.Contains(idRolAdministrador))
                    ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "No puede quitarse su propio rol de Administrador");
            }

            if (!ModelState.IsValid)
            {
                await CargarRolesAsync(modelo);
                return View(modelo);
            }

            usuario.NombreUsuario = modelo.NombreUsuario;
            usuario.NombreCompleto = modelo.NombreCompleto.Trim();
            usuario.Correo = string.IsNullOrWhiteSpace(modelo.Correo) ? null : modelo.Correo.Trim();
            usuario.Activo = modelo.Activo;

            if (!string.IsNullOrWhiteSpace(modelo.Contrasena))
                usuario.ContrasenaHash = PasswordHelper.Cifrar(modelo.Contrasena);

            var rolesValidos = await ObtenerRolesValidosAsync(modelo.RolesSeleccionados);
            var rolesActuales = usuario.UsuarioRoles.Select(ur => ur.IdRol).ToList();

            var rolesQuitar = usuario.UsuarioRoles
                .Where(ur => !rolesValidos.Contains(ur.IdRol))
                .ToList();
            _context.UsuarioRoles.RemoveRange(rolesQuitar);

            foreach (var idRol in rolesValidos.Where(idRol => !rolesActuales.Contains(idRol)))
            {
                usuario.UsuarioRoles.Add(new UsuarioRol { IdRol = idRol });
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Usuario {usuario.NombreUsuario} actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            if (id == ObtenerIdUsuarioActual())
            {
                TempData["Error"] = "No puede desactivar su propio usuario.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            usuario.Activo = !usuario.Activo;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = usuario.Activo
                ? $"Usuario {usuario.NombreUsuario} activado correctamente."
                : $"Usuario {usuario.NombreUsuario} desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarRolesAsync(UsuarioFormViewModel modelo)
        {
            modelo.RolesDisponibles = await _context.Roles
                .AsNoTracking()
                .Where(r => r.Activo)
                .OrderBy(r => r.Nombre)
                .ToListAsync();
        }

        private async Task<List<int>> ObtenerRolesValidosAsync(List<int> rolesSeleccionados)
        {
            return await _context.Roles
                .Where(r => r.Activo && rolesSeleccionados.Contains(r.IdRol))
                .Select(r => r.IdRol)
                .ToListAsync();
        }

        private int ObtenerIdUsuarioActual()
        {
            return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        }
    }
}