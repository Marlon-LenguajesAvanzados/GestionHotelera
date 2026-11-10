namespace GestionHotelera.Models.ViewModels
{
    public class OpcionMenu
    {
        public string Modulo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Controlador { get; set; } = string.Empty;
        public string Accion { get; set; } = "Index";
        public string[] Roles { get; set; } = Array.Empty<string>();
    }
}