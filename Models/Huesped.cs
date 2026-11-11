using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionHotelera.Helpers;

namespace GestionHotelera.Models
{
    public class Huesped
    {
        [Key]
        public int IdHuesped { get; set; }

        [Required(ErrorMessage = "El tipo de identificación es obligatorio")]
        [StringLength(20)]
        [Display(Name = "Tipo de identificación")]
        public string TipoIdentificacion { get; set; } = TiposIdentificacion.Cedula;

        [Required(ErrorMessage = "La identificación es obligatoria")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "La identificación debe tener entre 5 y 20 caracteres")]
        [RegularExpression(@"^[0-9A-Za-z-]+$", ErrorMessage = "Solo números, letras y guion, sin espacios")]
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(80, ErrorMessage = "Máximo 80 caracteres")]
        [Display(Name = "Apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Teléfono no válido")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Correo no válido")]
        [StringLength(120, ErrorMessage = "Máximo 120 caracteres")]
        [Display(Name = "Correo")]
        public string? Correo { get; set; }

        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Display(Name = "Nacionalidad")]
        public string? Nacionalidad { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Display(Name = "Huésped activo")]
        public bool Activo { get; set; } = true;

        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellidos}";
    }
}