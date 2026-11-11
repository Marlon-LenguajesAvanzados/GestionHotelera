namespace GestionHotelera.Models.ViewModels
{
    public class EstadiasIndexViewModel
    {
        public DateTime Hoy { get; set; }
        public List<Reserva> Llegadas { get; set; } = new();
        public List<Estadia> Salidas { get; set; } = new();
        public List<Estadia> EnCasa { get; set; } = new();
    }
}