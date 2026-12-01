using System.ComponentModel.DataAnnotations;

namespace GestionHotelera.Models
{
    public class OpcionMenu
    {
        [Key]
        public int IdOpcionMenu { get; set; }

        [Required]
        [StringLength(50)]
        public string Modulo { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Controlador { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Accion { get; set; } = "Index";

        public int Orden { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<RolOpcionMenu> RolOpciones { get; set; } = new List<RolOpcionMenu>();
    }
}