using System.ComponentModel.DataAnnotations;
using ProyectoDiseño.Models;
using ProyectoDiseño.Services;

namespace ProyectoDiseño.ViewsModels;

public class CheckoutViewModel
{
    public List<LineaResumen> Lineas { get; set; } = [];
    public decimal TarifaDelivery { get; set; }
    public bool DeliveryHabilitado { get; set; }
    public bool YapeHabilitado { get; set; }
    public bool PosDelivery { get; set; }

    [Required]
    [RegularExpression("^(SALON|PARA_LLEVAR|DELIVERY)$", ErrorMessage = "Selecciona un tipo de atención válido.")]
    public string TipoAtencion { get; set; } = "PARA_LLEVAR";

    public int? IdMesa { get; set; }
    public List<Mesa> MesasDisponibles { get; set; } = [];

    [Required(ErrorMessage = "Ingresa un teléfono de contacto.")]
    [StringLength(20)]
    [RegularExpression(@"^[+0-9 ()-]{7,20}$", ErrorMessage = "Revisa el teléfono.")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Direccion { get; set; }

    [StringLength(250)]
    public string? Referencia { get; set; }

    [Required]
    [RegularExpression("^(EFECTIVO|YAPE|TARJETA)$", ErrorMessage = "Selecciona un medio de pago válido.")]
    public string MedioPago { get; set; } = "EFECTIVO";

    [Required]
    public string? Token { get; set; }

    public decimal TotalMostrado { get; set; }

    // Aquí van Subtotal y Total al final de CheckoutViewModel:
    public decimal Subtotal => Lineas.Sum(x => x.Subtotal);
    public decimal Total => Subtotal + (TipoAtencion == "DELIVERY" ? TarifaDelivery : 0);
}