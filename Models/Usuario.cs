using System.ComponentModel.DataAnnotations;

namespace GestionHotelera.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(120)]
        public string NombreCompleto { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Correo no válido")]
        [StringLength(120)]
        public string? Correo { get; set; }

        [Required]
        [StringLength(256)]
        public string ContrasenaHash { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? UltimoAcceso { get; set; }

        public ICollection<UsuarioRol> UsuarioRoles { get; set; } = new List<UsuarioRol>();
    }
}