using System.ComponentModel.DataAnnotations;
using ProyectoDiseño.Models;
namespace ProyectoDiseño.ViewsModels;

public class CartaViewModel
{
    public List<Producto> Productos { get; set; } = [];
    public List<Categoria> Categorias { get; set; } = [];
    public string? Buscar { get; set; }
    public int? Categoria { get; set; }
    public int PedidosActivos { get; set; }
    public int CantidadCarrito { get; set; }
}
public class LineaCarrito
{
    public int IdProducto { get; set; }
    public int Cantidad { get; set; }
    public string? Observaciones { get; set; }
}
public class LineaResumen
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
    public string? Observaciones { get; set; }
    public decimal Subtotal => Precio * Cantidad;
}
public class PerfilViewModel
{
    [Required, StringLength(100)] public string Nombres { get; set; } = "";
    [Required, StringLength(100)] public string Apellidos { get; set; } = "";
    [StringLength(20), RegularExpression(@"^[+0-9 ()-]{7,20}$", ErrorMessage = "Revisa el teléfono.")]
    public string? Telefono { get; set; }
    [StringLength(250)] public string? Direccion { get; set; }
    [StringLength(250)] public string? ReferenciaDireccion { get; set; }
}
public class ProductoFormulario
{
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "Ingresa el nombre del producto.")]
    [StringLength(120)]
    [RegularExpression(@"^[^\d]+$", ErrorMessage = "El nombre del producto no puede contener números.")]
    public string Nombre { get; set; } = "";

    [StringLength(250)] public string? Descripcion { get; set; }
    [Range(typeof(decimal), "0.01", "99999")] public decimal Precio { get; set; }
    [Range(1, int.MaxValue)] public int IdCategoria { get; set; }
    public bool Disponible { get; set; } = true;
    public List<Categoria> Categorias { get; set; } = [];

    public Microsoft.AspNetCore.Http.IFormFile? Imagen { get; set; }

    public string? ImagenUrl { get; set; }
    public Microsoft.AspNetCore.Http.IFormFile? Images { get; set; }
    public string? ImagesUrl { get; set; }
}