namespace GestionHotelera.Models
{
    public class RolOpcionMenu
    {
        public int IdRol { get; set; }
        public Rol Rol { get; set; } = null!;

        public int IdOpcionMenu { get; set; }
        public OpcionMenu OpcionMenu { get; set; } = null!;
    }
}