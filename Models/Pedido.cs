using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Pedido
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdPedido { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required, StringLength(15)]
        [RegularExpression("^(SALON|PARA_LLEVAR|DELIVERY)$")]
        public string TipoAtencion { get; set; } = string.Empty;

        [Required, StringLength(20)]
        [RegularExpression(
            "^(REGISTRADO|EN_COCINA|LISTO|ENTREGADO|CANCELADO)$")]
        public string Estado { get; set; } = "REGISTRADO";

        [StringLength(250)]
        public string? DireccionEntrega { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        [Range(typeof(decimal), "0", "99999999.99")]
        public decimal CostoDelivery { get; set; } = 0;

        [Required, StringLength(20)]
        public string MedioPagoSolicitado { get; set; } = "EFECTIVO";
        [Required, StringLength(20)]
        public string EstadoPago { get; set; } = "PENDIENTE";
        [StringLength(80)] public string? ReferenciaPago { get; set; }
        [StringLength(20)] public string? TelefonoContacto { get; set; }
        [StringLength(250)] public string? ReferenciaEntrega { get; set; }
        [StringLength(32)] public string? TokenConfirmacion { get; set; }
        [Timestamp] public byte[] Version { get; set; } = [];

        public int IdUsuarioRegistro { get; set; }
        public Usuario UsuarioRegistro { get; set; } = null!;
        public int? IdUsuarioCliente { get; set; }
        public Usuario? UsuarioCliente { get; set; }
        public int? IdMesa { get; set; }
        public Mesa? Mesa { get; set; }
        public ICollection<DetallePedido> DetallesPedido { get; set; }
            = new List<DetallePedido>();
        public Venta? Venta { get; set; }
    }
}
