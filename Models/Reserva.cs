using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GestionHotelera.Helpers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    public class Reserva
    {
        [Key]
        public int IdReserva { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione el huésped")]
        [Display(Name = "Huésped")]
        public int IdHuesped { get; set; }

        [ValidateNever]
        public Huesped Huesped { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione la habitación")]
        [Display(Name = "Habitación")]
        public int IdHabitacion { get; set; }

        [ValidateNever]
        public Habitacion Habitacion { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de entrada es obligatoria")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        [Display(Name = "Fecha de entrada")]
        public DateTime FechaEntrada { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La fecha de salida es obligatoria")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        [Display(Name = "Fecha de salida")]
        public DateTime FechaSalida { get; set; } = DateTime.Today.AddDays(1);

        [Range(1, 10, ErrorMessage = "La cantidad de huéspedes debe estar entre 1 y 10")]
        [Display(Name = "Cantidad de huéspedes")]
        public int CantidadHuespedes { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Tarifa por noche")]
        public decimal TarifaNoche { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = EstadosReserva.Confirmada;

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        public int IdUsuarioRegistro { get; set; }

        [ValidateNever]
        public Usuario UsuarioRegistro { get; set; } = null!;

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
        [Display(Name = "Motivo de cancelación")]
        public string? MotivoCancelacion { get; set; }

        public DateTime? FechaCancelacion { get; set; }

        [NotMapped]
        public int Noches => (FechaSalida.Date - FechaEntrada.Date).Days;

        [NotMapped]
        public decimal TotalHospedaje => Noches * TarifaNoche;
    }
}