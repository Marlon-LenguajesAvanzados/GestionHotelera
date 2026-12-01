namespace GestionHotelera.Models.ViewModels
{
    public class DisponibilidadViewModel
    {
        public DateTime Entrada { get; set; }
        public DateTime Salida { get; set; }
        public int Personas { get; set; }
        public List<Habitacion> Habitaciones { get; set; } = new();
        public string? Error { get; set; }

        public int Noches => (Salida.Date - Entrada.Date).Days;
    }
}