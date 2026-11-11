using GestionHotelera.Helpers;

namespace GestionHotelera.Models.ViewModels
{
    public class InicioViewModel
    {
        public int TotalHabitaciones { get; set; }
        public Dictionary<string, int> PorEstado { get; set; } = new();
        public int LlegadasPendientes { get; set; }
        public int SalidasPendientes { get; set; }
        public int HuespedesEnCasa { get; set; }
        public List<Reserva> ProximasLlegadas { get; set; } = new();
        public bool PuedeReservar { get; set; }
        public bool PuedeRecepcion { get; set; }
        public bool PuedeVerHabitaciones { get; set; }

        public int Cantidad(string estado) => PorEstado.TryGetValue(estado, out var valor) ? valor : 0;

        public int PorcentajeOcupacion => TotalHabitaciones == 0
            ? 0
            : (int)Math.Round(Cantidad(EstadosHabitacion.Ocupada) * 100.0 / TotalHabitaciones);
    }
}