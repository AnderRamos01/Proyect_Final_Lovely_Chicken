using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Producto
    {
        
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdProducto { get; set; }

        [Required, StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Descripcion { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        [Range(typeof(decimal), "0", "99999999.99")]
        public decimal Precio { get; set; }

        [Required]
        public bool Disponible { get; set; } = true;

        [StringLength(250)]
        public string? ImagenUrl { get; set; }

        public int IdCategoria { get; set; }
        public Categoria Categoria { get; set; } = null!;


        [StringLength(250)]
        public string? ImagesUrl { get; set; }
        public ICollection<DetallePedido> DetallesPedido { get; set; }
            = new List<DetallePedido>();
        public ICollection<ProductoInsumo> ProductosInsumos { get; set; }
            = new List<ProductoInsumo>();
    }
}
