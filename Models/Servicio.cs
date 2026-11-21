using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionHotelera.Models
{
    /// <summary>
    /// Additional service the hotel sells to guests (restaurant, laundry, spa...). RF-10.
    /// Consumptions (RF-11) will reference this table.
    /// </summary>
    public class Servicio
    {
        [Key]
        public int IdServicio { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(80, ErrorMessage = "Máximo 80 caracteres")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La categoría es obligatoria")]
        [StringLength(30)]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Máximo 250 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(100, 1000000, ErrorMessage = "El precio debe estar entre ₡100 y ₡1 000 000")]
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Precio (₡)")]
        public decimal Precio { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;
    }

    /// <summary>
    /// Allowed service categories (also enforced by a CHECK constraint in the database).
    /// </summary>
    public static class CategoriasServicio
    {
        public static readonly string[] Todas = { "Restaurante", "Bar", "Lavandería", "Spa", "Transporte", "Tours", "Otro" };
    }
}
