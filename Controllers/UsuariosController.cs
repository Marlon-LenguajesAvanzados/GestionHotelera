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

            var rolesValidos = await _context.Roles
                .Where(r => r.Activo && modelo.RolesSeleccionados.Contains(r.IdRol))
                .Select(r => r.IdRol)
                .ToListAsync();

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

        private async Task CargarRolesAsync(UsuarioFormViewModel modelo)
        {
            modelo.RolesDisponibles = await _context.Roles
                .AsNoTracking()
                .Where(r => r.Activo)
                .OrderBy(r => r.Nombre)
                .ToListAsync();
        }
    }
}