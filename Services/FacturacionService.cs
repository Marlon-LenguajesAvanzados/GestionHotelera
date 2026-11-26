using GestionHotelera.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Services
{
    /// <summary>
    /// WCF billing service implementation: lodging (nights x rate) + consumptions + 13% VAT (IVA).
    /// </summary>
    public class FacturacionService : IFacturacionService
    {
        /// <summary>Costa Rica VAT rate.</summary>
        public const decimal TasaIva = 0.13m;

        private readonly ApplicationDBContext _context;

        public FacturacionService(ApplicationDBContext context)
        {
            _context = context;
        }

        public CalculoFactura CalcularFactura(int idEstadia)
        {
            var estadia = _context.Estadias
                .AsNoTracking()
                .Include(e => e.Reserva).ThenInclude(r => r.Huesped)
                .Include(e => e.Reserva).ThenInclude(r => r.Habitacion)
                .FirstOrDefault(e => e.IdEstadia == idEstadia);

            if (estadia == null)
                return new CalculoFactura { Exito = false, Mensaje = "La estadía no existe." };

            // LINQ: charges of the stay grouped as invoice lines.
            var lineas = _context.Consumos
                .AsNoTracking()
                .Where(c => c.IdEstadia == idEstadia)
                .Select(c => new LineaConsumo
                {
                    Servicio = c.Servicio.Nombre,
                    Cantidad = c.Cantidad,
                    PrecioUnitario = c.PrecioUnitario,
                    Subtotal = c.Cantidad * c.PrecioUnitario
                })
                .ToList();

            var noches = Math.Max(1, estadia.Reserva.Noches);
            var hospedaje = noches * estadia.Reserva.TarifaNoche;
            var consumos = lineas.Sum(l => l.Subtotal);
            var impuesto = Math.Round((hospedaje + consumos) * TasaIva, 2);

            return new CalculoFactura
            {
                Exito = true,
                IdEstadia = idEstadia,
                Huesped = $"{estadia.Reserva.Huesped.Nombre} {estadia.Reserva.Huesped.Apellidos}",
                Habitacion = estadia.Reserva.Habitacion.Numero,
                Noches = noches,
                TarifaNoche = estadia.Reserva.TarifaNoche,
                SubtotalHospedaje = hospedaje,
                SubtotalConsumos = consumos,
                Impuesto = impuesto,
                Total = hospedaje + consumos + impuesto,
                Consumos = lineas
            };
        }
    }
}
