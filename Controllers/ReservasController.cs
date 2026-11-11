using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using GestionHotelera.Models.ViewModels;
using GestionHotelera.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Controllers
{
    [ValidarPermiso]
    public class ReservasController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ReservaService _reservaService;

        public ReservasController(ApplicationDBContext context, ReservaService reservaService)
        {
            _context = context;
            _reservaService = reservaService;
        }

        [HttpGet]
        public async Task<IActionResult> Disponibilidad()
        {
            await CargarTiposAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BuscarDisponibles(DateTime entrada, DateTime salida, int personas = 1, int? idTipo = null)
        {
            var modelo = new DisponibilidadViewModel
            {
                Entrada = entrada.Date,
                Salida = salida.Date,
                Personas = personas
            };

            modelo.Error = ReservaService.ValidarFechas(entrada, salida);

            if (modelo.Error == null && (personas < 1 || personas > 10))
                modelo.Error = "La cantidad de personas debe estar entre 1 y 10";

            if (modelo.Error == null)
                modelo.Habitaciones = await _reservaService.ObtenerDisponiblesAsync(modelo.Entrada, modelo.Salida, personas, idTipo);

            return PartialView("_ResultadosDisponibilidad", modelo);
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