using System.Runtime.Serialization;
using CoreWCF;

namespace GestionHotelera.Services
{
    /// <summary>
    /// WCF contract of the billing service. Exposed as a SOAP endpoint at
    /// /Services/FacturacionService.svc (WSDL: add ?wsdl) and also used by FacturasController.
    /// </summary>
    [ServiceContract(Namespace = "http://colibridorado.cr/facturacion")]
    public interface IFacturacionService
    {
        /// <summary>Calculates the invoice amounts of a stay without saving anything.</summary>
        [OperationContract]
        CalculoFactura CalcularFactura(int idEstadia);
    }

    /// <summary>
    /// Result of the invoice calculation, serialized by WCF.
    /// </summary>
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
