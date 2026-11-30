using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoDiseño.Models
{
    public class Usuario
    {

        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdUsuario { get; set; }

        [Required, StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(20)]
        public string? TipoDocumento { get; set; }

        [StringLength(20)]
        public string? NumeroDocumento { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [EmailAddress, StringLength(254)]
        public string? Correo { get; set; }

        public string? PasswordHash { get; set; }

        [StringLength(250)]
        public string? Direccion { get; set; }

        [StringLength(250)]
        public string? ReferenciaDireccion { get; set; }

        [Required]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Required]
        public bool Activo { get; set; } = true;

        public int IdRol { get; set; }
        public Rol Rol { get; set; } = null!;

        public ICollection<Pedido> PedidosRegistrados { get; set; }
            = new List<Pedido>();
        public ICollection<Pedido> PedidosCliente { get; set; }
            = new List<Pedido>();

        public ICollection<Caja> CajasAbiertas { get; set; }
            = new List<Caja>();

        public ICollection<Caja> CajasCerradas { get; set; }
            = new List<Caja>();

        public ICollection<Venta> Ventas { get; set; }
            = new List<Venta>();

        public ICollection<MovimientoCaja> MovimientosCaja { get; set; }
            = new List<MovimientoCaja>();
    }
}
