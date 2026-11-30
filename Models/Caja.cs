using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Caja
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdCaja { get; set; }

        [Required]
        public DateTime FechaApertura { get; set; } = DateTime.Now;

        public DateTime? FechaCierre { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal SaldoInicial { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? EfectivoContado { get; set; }

        [Required, StringLength(10)]
        public string Estado { get; set; } = "ABIERTA";
        public int IdUsuarioApertura { get; set; }
        public Usuario UsuarioApertura { get; set; } = null!;
        public int? IdUsuarioCierre { get; set; }
        public Usuario? UsuarioCierre { get; set; }
        public ICollection<Venta> Ventas { get; set; }
            = new List<Venta>();
        public ICollection<MovimientoCaja> MovimientosCaja { get; set; }
            = new List<MovimientoCaja>();
    }
}
