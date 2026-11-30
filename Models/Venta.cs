using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Venta
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdVenta { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required, Column(TypeName = "decimal(10,2)")]
        [Range(typeof(decimal), "0", "99999999.99")]
        public decimal Total { get; set; }

        [Required, StringLength(20)]
        [RegularExpression(
            "^(EFECTIVO|TARJETA|YAPE|PLIN|TRANSFERENCIA)$")]
        public string MedioPago { get; set; } = string.Empty;

        // Relacion de 1 : 1 con Pedido
        public int IdPedido { get; set; }
        public Pedido Pedido { get; set; } = null!;

        // Relacion de M : 1 con Usuario (cajero)
        public int IdCajero { get; set; }
        public Usuario Cajero { get; set; } = null!;

        // Relacion de M : 1 con Caja
        public int IdCaja { get; set; }
        public Caja Caja { get; set; } = null!;
    }
}
