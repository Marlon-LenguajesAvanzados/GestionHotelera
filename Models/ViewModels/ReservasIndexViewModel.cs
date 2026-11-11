namespace GestionHotelera.Models.ViewModels
{
    public class ReservasIndexViewModel
    {
        public List<Reserva> Reservas { get; set; } = new();
        public Dictionary<string, int> Resumen { get; set; } = new();
        public string? Estado { get; set; }
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public string? Buscar { get; set; }
    }
}