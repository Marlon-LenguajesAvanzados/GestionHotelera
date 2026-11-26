namespace GestionHotelera.Models.ViewModels
{
    /// <summary>
    /// Data for the consumptions screen: open stays to choose from, the selected stay
    /// with its charges, and the active services that can be charged.
    /// </summary>
    public class ConsumosIndexViewModel
    {
        public List<Estadia> EstadiasAbiertas { get; set; } = new();
        public Estadia? EstadiaSeleccionada { get; set; }
        public List<Consumo> Consumos { get; set; } = new();
        public List<Servicio> ServiciosActivos { get; set; } = new();
        public decimal TotalConsumos => Consumos.Sum(c => c.Subtotal);
    }
}
