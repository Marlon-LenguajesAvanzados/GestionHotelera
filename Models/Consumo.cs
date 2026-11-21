using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    /// <summary>
    /// A service charged to an open stay (RF-11). The unit price is copied from the
    /// service at the moment of the charge, so later price changes do not alter it.
    /// </summary>
    public class Consumo
    {
        [Key]
        public int IdConsumo { get; set; }

        public int IdEstadia { get; set; }

        [ValidateNever]
        public Estadia Estadia { get; set; } = null!;

        public int IdServicio { get; set; }

        [ValidateNever]
        public Servicio Servicio { get; set; } = null!;

        [Range(1, 100, ErrorMessage = "La cantidad debe estar entre 1 y 100")]
        public int Cantidad { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int IdUsuarioRegistro { get; set; }

        [ValidateNever]
        public Usuario UsuarioRegistro { get; set; } = null!;

        [NotMapped]
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
