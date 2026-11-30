using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Insumo
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdInsumo { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required, StringLength(20)]
        public string UnidadMedida { get; set; } = string.Empty;

        [Required, Column(TypeName = "decimal(12,3)")]
        public decimal StockActual { get; set; }

        [Required, Column(TypeName = "decimal(12,3)")]
        public decimal StockMinimo { get; set; }

        [Required]
        public bool Activo { get; set; } = true;

        public ICollection<ProductoInsumo> ProductosInsumos { get; set; }
            = new List<ProductoInsumo>();
    }
}
