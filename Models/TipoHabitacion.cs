using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    public class TipoHabitacion
    {
        [Key]
        public int IdTipoHabitacion { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Máximo 250 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La capacidad es obligatoria")]
        [Range(1, 10, ErrorMessage = "La capacidad debe estar entre 1 y 10 personas")]
        [Display(Name = "Capacidad (personas)")]
        public int Capacidad { get; set; } = 1;

        [Required(ErrorMessage = "La tarifa es obligatoria")]
        [Range(1000, 5000000, ErrorMessage = "La tarifa debe estar entre ₡1 000 y ₡5 000 000")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Tarifa por noche (₡)")]
        public decimal TarifaNoche { get; set; }

        [ValidateNever]
        public ICollection<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
    }
}