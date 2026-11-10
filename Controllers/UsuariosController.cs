using GestionHotelera.Helpers;
using GestionHotelera.Models.Data;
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
    }
}