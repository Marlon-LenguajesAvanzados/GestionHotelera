using GestionHotelera.Helpers;

namespace GestionHotelera.Models.ViewModels
{
    /// <summary>
    /// Data for the guest history screen (RF-09).
    /// </summary>
    public class HistorialHuespedViewModel
    {
        public Huesped Huesped { get; set; } = null!;

        public List<HistorialRegistro> Registros { get; set; } = new();

        public int TotalReservas => Registros.Count;

        /// <summary>Stays that already have a check-out.</summary>
        public int EstadiasCompletadas => Registros.Count(r => r.Estadia?.FechaCheckOut != null);

        /// <summary>Nights of the reservations that were not cancelled.</summary>
        public int NochesTotales => Registros
            .Where(r => r.Reserva.Estado != EstadosReserva.Cancelada)
            .Sum(r => r.Reserva.Noches);
    }

    /// <summary>
    /// One reservation of the guest and its stay, when the check-in was done.
    /// </summary>
    public class HistorialRegistro
    {
        public Reserva Reserva { get; set; } = null!;

        public Estadia? Estadia { get; set; }
    }
}
