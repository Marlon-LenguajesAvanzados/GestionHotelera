namespace GestionHotelera.Models.ViewModels
{
    public class HabitacionesIndexViewModel
    {
        public List<Habitacion> Habitaciones { get; set; } = new();
        public Dictionary<string, int> Resumen { get; set; } = new();
        public List<int> Pisos { get; set; } = new();
        public List<TipoHabitacion> Tipos { get; set; } = new();
        public int? Piso { get; set; }
        public int? IdTipo { get; set; }
        public string? Estado { get; set; }
    }
}