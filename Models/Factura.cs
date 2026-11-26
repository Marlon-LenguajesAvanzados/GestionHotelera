using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    /// <summary>
    /// Invoice of a stay (RF-12). Amounts are calculated by the WCF billing service
    /// and stored so the invoice never changes after it is issued.
    /// </summary>
    public class Factura
    {
        [Key]
        public int IdFactura { get; set; }

        [StringLength(20)]
        public string NumeroFactura { get; set; } = string.Empty;

        public int IdEstadia { get; set; }

        [ValidateNever]
        public Estadia Estadia { get; set; } = null!;

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public int Noches { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TarifaNoche { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal SubtotalHospedaje { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal SubtotalConsumos { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Impuesto { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal Total { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = EstadosFactura.Pendiente;

        public int IdUsuarioEmision { get; set; }

        [ValidateNever]
        public Usuario UsuarioEmision { get; set; } = null!;

        [ValidateNever]
        public ICollection<Pago> Pagos { get; set; } = new List<Pago>();

        [NotMapped]
        public decimal MontoPagado => Pagos.Sum(p => p.Monto);

        [NotMapped]
        public decimal Saldo => Total - MontoPagado;
    }

    public static class EstadosFactura
    {
        public const string Pendiente = "Pendiente";
        public const string Pagada = "Pagada";
        public static readonly string[] Todos = { Pendiente, Pagada };
    }
}
