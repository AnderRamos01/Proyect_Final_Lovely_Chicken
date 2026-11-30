using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class MovimientoCaja
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMovimiento { get; set; }

        [Required]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required, StringLength(10)]
        [RegularExpression("^(INGRESO|EGRESO)$")]
        public string Tipo { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Concepto { get; set; } = string.Empty;

        [Required, Column(TypeName = "decimal(10,2)")]
        [Range(typeof(decimal), "0.01", "99999999.99")]
        public decimal Monto { get; set; }
        public int IdCaja { get; set; }
        public Caja Caja { get; set; } = null!;
        public int IdUsuario { get; set; }
        public Usuario Usuario { get; set; } = null!;
    }
}
