namespace ProyectoDiseño.Services;
public class TiendaOptions
{
    public string Direccion { get; set; } = "";
    public string Horario { get; set; } = "";
    public bool DeliveryHabilitado { get; set; }
    public decimal TarifaDelivery { get; set; }
    public bool PosDelivery { get; set; }
    public string YapeNumero { get; set; } = "";
    public string YapeTitular { get; set; } = "";
    public string YapeQrRuta { get; set; } = "";
    public bool YapeDisponible => !string.IsNullOrWhiteSpace(YapeNumero) && !string.IsNullOrWhiteSpace(YapeTitular);
}
