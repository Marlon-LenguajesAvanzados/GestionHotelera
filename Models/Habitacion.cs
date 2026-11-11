using System.ComponentModel.DataAnnotations;
using GestionHotelera.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    public class Habitacion
    {
        [Key]
        public int IdHabitacion { get; set; }

        [Required(ErrorMessage = "El número es obligatorio")]
        [StringLength(10, ErrorMessage = "Máximo 10 caracteres")]
        [RegularExpression(@"^[0-9A-Za-z-]+$", ErrorMessage = "Solo números, letras y guion, sin espacios")]
        [Display(Name = "Número")]
        public string Numero { get; set; } = string.Empty;

        [Required(ErrorMessage = "El piso es obligatorio")]
        [Range(1, 20, ErrorMessage = "El piso debe estar entre 1 y 20")]
        [Display(Name = "Piso")]
        public int Piso { get; set; } = 1;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione el tipo de habitación")]
        [Display(Name = "Tipo de habitación")]
        public int IdTipoHabitacion { get; set; }

        [ValidateNever]
        public TipoHabitacion TipoHabitacion { get; set; } = null!;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = EstadosHabitacion.Disponible;

        [StringLength(250, ErrorMessage = "Máximo 250 caracteres")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        [Display(Name = "Habitación activa")]
        public bool Activo { get; set; } = true;
    }
}