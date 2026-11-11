using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models.ViewModels
{
    public class RolFormViewModel
    {
        public int IdRol { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [Display(Name = "Nombre del rol")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Display(Name = "Rol activo")]
        public bool Activo { get; set; } = true;

        public List<int> OpcionesSeleccionadas { get; set; } = new();

        [ValidateNever]
        public List<OpcionMenu> OpcionesDisponibles { get; set; } = new();

        [BindNever]
        public bool EsAdministrador { get; set; }
    }
}