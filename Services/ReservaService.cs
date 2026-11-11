using GestionHotelera.Helpers;
using GestionHotelera.Models;
using GestionHotelera.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Services
{
    public class ReservaService
    {
        private readonly ApplicationDBContext _context;

        public ReservaService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Habitacion>> ObtenerDisponiblesAsync(DateTime entrada, DateTime salida, int personas, int? idTipo = null, int idReservaExcluir = 0)
        {
            var ocupadas = ConsultarOcupadas(entrada, salida, idReservaExcluir);

            var consulta = _context.Habitaciones
                .AsNoTracking()
                .Include(h => h.TipoHabitacion)
                .Where(h => h.Activo
                    && h.Estado != EstadosHabitacion.Mantenimiento
                    && h.TipoHabitacion.Capacidad >= personas
                    && !ocupadas.Contains(h.IdHabitacion));

            if (idTipo.HasValue)
                consulta = consulta.Where(h => h.IdTipoHabitacion == idTipo.Value);

            return await consulta
                .OrderBy(h => h.TipoHabitacion.TarifaNoche)
                .ThenBy(h => h.Numero)
                .ToListAsync();
        }

        public async Task<bool> EstaDisponibleAsync(int idHabitacion, DateTime entrada, DateTime salida, int idReservaExcluir = 0)
        {
            return !await ConsultarOcupadas(entrada, salida, idReservaExcluir)
                .AnyAsync(id => id == idHabitacion);
        }

        public static string? ValidarFechas(DateTime entrada, DateTime salida)
        {
            if (entrada == default || salida == default)
                return "Seleccione la fecha de entrada y la fecha de salida";

            if (entrada.Date < DateTime.Today)
                return "La fecha de entrada no puede ser anterior a hoy";

            if (salida.Date <= entrada.Date)
                return "La fecha de salida debe ser posterior a la fecha de entrada";

            if ((salida.Date - entrada.Date).Days > 30)
                return "La estadía máxima es de 30 noches";

            return null;
        }

        private IQueryable<int> ConsultarOcupadas(DateTime entrada, DateTime salida, int idReservaExcluir)
        {
            return _context.Reservas
                .Where(r => EstadosReserva.Activas.Contains(r.Estado)
                    && r.IdReserva != idReservaExcluir
                    && r.FechaEntrada < salida
                    && r.FechaSalida > entrada)
                .Select(r => r.IdHabitacion);
        }
    }
}