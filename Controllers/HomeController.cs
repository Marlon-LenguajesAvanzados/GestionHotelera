using System.Diagnostics;
using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using GestionHotelera.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly PermisoService _permisoService;

        public HomeController(ApplicationDBContext context, PermisoService permisoService)
        {
            _context = context;
            _permisoService = permisoService;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var idUsuario = User.ObtenerIdUsuario();

            var estados = await _context.Habitaciones
                .AsNoTracking()
                .Where(h => h.Activo)
                .Select(h => h.Estado)
                .ToListAsync();

            var modelo = new InicioViewModel
            {
                TotalHabitaciones = estados.Count,
                PorEstado = estados
                    .GroupBy(e => e)
                    .ToDictionary(g => g.Key, g => g.Count()),

                LlegadasPendientes = await _context.Reservas
                    .CountAsync(r => r.Estado == EstadosReserva.Confirmada
                        && r.FechaEntrada <= hoy
                        && r.FechaSalida > hoy),

                SalidasPendientes = await _context.Estadias
                    .CountAsync(e => e.FechaCheckOut == null && e.Reserva.FechaSalida <= hoy),

                HuespedesEnCasa = await _context.Estadias
                    .CountAsync(e => e.FechaCheckOut == null),

                ProximasLlegadas = await _context.Reservas
                    .AsNoTracking()
                    .Include(r => r.Huesped)
                    .Include(r => r.Habitacion)
                        .ThenInclude(h => h.TipoHabitacion)
                    .Where(r => r.Estado == EstadosReserva.Confirmada
                        && r.FechaEntrada >= hoy
                        && r.FechaEntrada <= hoy.AddDays(7))
                    .OrderBy(r => r.FechaEntrada)
                    .ThenBy(r => r.Habitacion.Numero)
                    .Take(8)
                    .ToListAsync(),

                PuedeReservar = await PuedeAsync(idUsuario, "Reservas"),
                PuedeRecepcion = await PuedeAsync(idUsuario, "Estadias"),
                PuedeVerHabitaciones = await PuedeAsync(idUsuario, "Habitaciones")
            };

            return View(modelo);
        }

        [AllowAnonymous]
        public IActionResult Estado(int id)
        {
            if (id < 400 || id > 599)
                id = 404;

            Response.StatusCode = id;
            return View(id);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private async Task<bool> PuedeAsync(int idUsuario, string controlador)
        {
            return User.IsInRole(RolesSistema.Administrador)
                || await _permisoService.TienePermisoAsync(idUsuario, controlador);
        }
    }
}