namespace GestionHotelera.Models.ViewModels
{
    public class RolListadoViewModel
    {
        public int IdRol { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
        public int CantidadUsuarios { get; set; }
        public int CantidadOpciones { get; set; }
        public bool EsAdministrador { get; set; }
    }
}
