using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Mesa
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdMesa { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int Numero { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int Capacidad { get; set; }

        [Required]
        public bool Activa { get; set; } = true;
        [Required, StringLength(20)]
        public string Estado { get; set; } = "DISPONIBLE";

        public ICollection<Pedido> Pedidos { get; set; }
            = new List<Pedido>();
    }
}