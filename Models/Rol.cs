using System.ComponentModel.DataAnnotations;

namespace GestionHotelera.Models
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();

        public ICollection<RolOpcionMenu> RolOpciones { get; set; } = new List<RolOpcionMenu>();
    }
}