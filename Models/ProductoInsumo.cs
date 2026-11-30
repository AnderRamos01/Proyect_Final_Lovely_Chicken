using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class ProductoInsumo
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdProductoInsumo { get; set; }

        [Required, Column(TypeName = "decimal(12,3)")]
        [Range(typeof(decimal), "0.001", "999999999.999")]
        public decimal Cantidad { get; set; }
        public int IdProducto { get; set; }
        public Producto Producto { get; set; } = null!;
        public int IdInsumo { get; set; }
        public Insumo Insumo { get; set; } = null!;
    }
}

