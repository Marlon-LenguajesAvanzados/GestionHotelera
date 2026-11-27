using GestionHotelera.Helpers;

namespace GestionHotelera.Models.ViewModels
{
    public class HistorialHuespedViewModel
    {
        public Huesped Huesped { get; set; } = null!;

        public List<HistorialRegistro> Registros { get; set; } = new();

        public int TotalReservas => Registros.Count;

        public int EstadiasCompletadas => Registros.Count(r => r.Estadia?.FechaCheckOut != null);

        public int NochesTotales => Registros
            .Where(r => r.Reserva.Estado != EstadosReserva.Cancelada)
            .Sum(r => r.Reserva.Noches);
    }

    public class HistorialRegistro
    {
        public Reserva Reserva { get; set; } = null!;

        public Estadia? Estadia { get; set; }
    }
}
