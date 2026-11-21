using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    /// <summary>
    /// Payment applied to an invoice (RF-13). An invoice can receive several partial payments.
    /// </summary>
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        public int IdFactura { get; set; }

        [ValidateNever]
        public Factura Factura { get; set; } = null!;

        [Range(1, 100000000, ErrorMessage = "El monto debe ser mayor a cero")]
        [Column(TypeName = "decimal(12,2)")]
        [Display(Name = "Monto (₡)")]
        public decimal Monto { get; set; }

        [Required(ErrorMessage = "Seleccione el método de pago")]
        [StringLength(20)]
        [Display(Name = "Método de pago")]
        public string Metodo { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres")]
        [RegularExpression(@"^[A-Za-z0-9\-]*$", ErrorMessage = "Solo letras, números y guiones")]
        [Display(Name = "Referencia / comprobante")]
        public string? Referencia { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int IdUsuarioRegistro { get; set; }

        [ValidateNever]
        public Usuario UsuarioRegistro { get; set; } = null!;
    }

    public static class MetodosPago
    {
        public static readonly string[] Todos = { "Efectivo", "Tarjeta", "Transferencia", "SINPE Móvil" };
    }
}
