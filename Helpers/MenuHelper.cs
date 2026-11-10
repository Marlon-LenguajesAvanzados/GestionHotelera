using System.Security.Claims;
using GestionHotelera.Models.ViewModels;

namespace GestionHotelera.Helpers
{
    public static class MenuHelper
    {
        private static readonly List<OpcionMenu> Opciones = new()
        {
            new OpcionMenu { Modulo = "Seguridad", Nombre = "Usuarios", Controlador = "Usuarios", Roles = new[] { RolesSistema.Administrador } },
            new OpcionMenu { Modulo = "Seguridad", Nombre = "Roles", Controlador = "Roles", Roles = new[] { RolesSistema.Administrador } },

            new OpcionMenu { Modulo = "Habitaciones", Nombre = "Tipos de habitación", Controlador = "TiposHabitacion", Roles = new[] { RolesSistema.Administrador } },
            new OpcionMenu { Modulo = "Habitaciones", Nombre = "Habitaciones", Controlador = "Habitaciones", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista } },

            new OpcionMenu { Modulo = "Reservas", Nombre = "Disponibilidad", Controlador = "Reservas", Accion = "Disponibilidad", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista } },
            new OpcionMenu { Modulo = "Reservas", Nombre = "Reservas", Controlador = "Reservas", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista } },
            new OpcionMenu { Modulo = "Reservas", Nombre = "Check-in / Check-out", Controlador = "Estadias", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista } },

            new OpcionMenu { Modulo = "Huéspedes", Nombre = "Huéspedes", Controlador = "Huespedes", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista } },
            new OpcionMenu { Modulo = "Huéspedes", Nombre = "Consumos", Controlador = "Consumos", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista } },

            new OpcionMenu { Modulo = "Facturación", Nombre = "Servicios", Controlador = "Servicios", Roles = new[] { RolesSistema.Administrador } },
            new OpcionMenu { Modulo = "Facturación", Nombre = "Facturas", Controlador = "Facturas", Roles = new[] { RolesSistema.Administrador, RolesSistema.Contabilidad } },
            new OpcionMenu { Modulo = "Facturación", Nombre = "Pagos", Controlador = "Pagos", Roles = new[] { RolesSistema.Administrador, RolesSistema.Contabilidad } },

            new OpcionMenu { Modulo = "Reportes", Nombre = "Reportes", Controlador = "Reportes", Roles = new[] { RolesSistema.Administrador, RolesSistema.Contabilidad } },
            new OpcionMenu { Modulo = "Reportes", Nombre = "Dashboard", Controlador = "Dashboard", Roles = new[] { RolesSistema.Administrador, RolesSistema.Recepcionista, RolesSistema.Contabilidad } }
        };

        public static List<OpcionMenu> ObtenerOpciones(ClaimsPrincipal usuario)
        {
            return Opciones
                .Where(o => o.Roles.Any(rol => usuario.IsInRole(rol)))
                .ToList();
        }
    }
}