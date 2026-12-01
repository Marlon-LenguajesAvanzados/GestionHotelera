using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Services
{
    public class PermisoService
    {
        private readonly ApplicationDBContext _context;

        public PermisoService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<OpcionMenu>> ObtenerOpcionesAsync(int idUsuario)
        {
            var roles = await _context.UsuarioRoles
                .AsNoTracking()
                .Where(ur => ur.IdUsuario == idUsuario && ur.Usuario.Activo && ur.Rol.Activo)
                .Select(ur => new { ur.IdRol, ur.Rol.Nombre })
                .ToListAsync();

            if (!roles.Any())
                return new List<OpcionMenu>();

            var consulta = _context.OpcionesMenu
                .AsNoTracking()
                .Where(o => o.Activo);

            if (!roles.Any(r => r.Nombre == RolesSistema.Administrador))
            {
                var idsRoles = roles.Select(r => r.IdRol).ToList();
                consulta = consulta.Where(o => o.RolOpciones.Any(ro => idsRoles.Contains(ro.IdRol)));
            }

            return await consulta
                .OrderBy(o => o.Orden)
                .ToListAsync();
        }

        public async Task<bool> TienePermisoAsync(int idUsuario, string controlador)
        {
            var opciones = await ObtenerOpcionesAsync(idUsuario);
            return opciones.Any(o => string.Equals(o.Controlador, controlador, StringComparison.OrdinalIgnoreCase));
        }
    }
}