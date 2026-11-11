using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace GestionHotelera.Models
{
    public class Estadia
    {
        [Key]
        public int IdEstadia { get; set; }

        [Display(Name = "Reserva")]
        public int IdReserva { get; set; }

        [ValidateNever]
        public Reserva Reserva { get; set; } = null!;

        [Display(Name = "Check-in")]
        public DateTime FechaCheckIn { get; set; }

        public int IdUsuarioCheckIn { get; set; }

        [ValidateNever]
        public Usuario UsuarioCheckIn { get; set; } = null!;

        [Display(Name = "Check-out")]
        public DateTime? FechaCheckOut { get; set; }

        public int? IdUsuarioCheckOut { get; set; }

        [ValidateNever]
        public Usuario? UsuarioCheckOut { get; set; }

        [StringLength(300)]
        [Display(Name = "Observaciones de llegada")]
        public string? Observaciones { get; set; }

        [NotMapped]
        public bool Abierta => FechaCheckOut == null;
    }
}