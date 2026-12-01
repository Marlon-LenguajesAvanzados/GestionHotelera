namespace GestionHotelera.Models.ViewModels
{
    public class ConsumosIndexViewModel
    {
        public List<Estadia> EstadiasAbiertas { get; set; } = new();
        public Estadia? EstadiaSeleccionada { get; set; }
        public List<Consumo> Consumos { get; set; } = new();
        public List<Servicio> ServiciosActivos { get; set; } = new();
        public decimal TotalConsumos => Consumos.Sum(c => c.Subtotal);
    }
}
