using System.ComponentModel.DataAnnotations;

namespace ProyectoDiseño.ViewsModels;

public class CerrarCajaViewModel
{
    public int IdCaja { get; set; }

    public decimal SaldoInicial { get; set; }

    public decimal VentasEfectivo { get; set; }

    public decimal VentasYape { get; set; }

    public decimal VentasTarjeta { get; set; }

    public decimal Ingresos { get; set; }

    public decimal Egresos { get; set; }

    public decimal EfectivoEsperado =>
        SaldoInicial + VentasEfectivo + Ingresos - Egresos;

    [Required(ErrorMessage = "Ingresa el efectivo que contaste.")]
    [Range(
        typeof(decimal),
        "0",
        "99999999.99",
        ErrorMessage = "Ingresa un importe entre 0 y 99999999.99.")]
    public decimal? EfectivoContado { get; set; }

    public decimal EsperadoMostrado { get; set; }
}
