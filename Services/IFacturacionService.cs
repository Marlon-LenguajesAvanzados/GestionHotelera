using System.Runtime.Serialization;
using CoreWCF;

namespace GestionHotelera.Services
{
    [ServiceContract(Namespace = "http://colibridorado.cr/facturacion")]
    public interface IFacturacionService
    {
        [OperationContract]
        CalculoFactura CalcularFactura(int idEstadia);
    }

    [DataContract]
    public class CalculoFactura
    {
        [DataMember] public bool Exito { get; set; }
        [DataMember] public string Mensaje { get; set; } = string.Empty;
        [DataMember] public int IdEstadia { get; set; }
        [DataMember] public string Huesped { get; set; } = string.Empty;
        [DataMember] public string Habitacion { get; set; } = string.Empty;
        [DataMember] public int Noches { get; set; }
        [DataMember] public decimal TarifaNoche { get; set; }
        [DataMember] public decimal SubtotalHospedaje { get; set; }
        [DataMember] public decimal SubtotalConsumos { get; set; }
        [DataMember] public decimal Impuesto { get; set; }
        [DataMember] public decimal Total { get; set; }
        [DataMember] public List<LineaConsumo> Consumos { get; set; } = new();
    }

    [DataContract]
    public class LineaConsumo
    {
        [DataMember] public string Servicio { get; set; } = string.Empty;
        [DataMember] public int Cantidad { get; set; }
        [DataMember] public decimal PrecioUnitario { get; set; }
        [DataMember] public decimal Subtotal { get; set; }
    }
}
