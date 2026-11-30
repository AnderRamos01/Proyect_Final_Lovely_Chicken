using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.ViewsModels;
namespace ProyectoDiseño.Services;
public class CarritoService(AppDbContext db)
{
    public List<LineaCarrito> Leer(ISession session, int usuario)
        => JsonSerializer.Deserialize<List<LineaCarrito>>(session.GetString($"carrito:{usuario}") ?? "[]") ?? [];
    public void Guardar(ISession session, int usuario, List<LineaCarrito> lineas)
    {
        session.SetString($"carrito:{usuario}", JsonSerializer.Serialize(lineas));
        session.Remove($"checkout:{usuario}");
    }
    public string Token(ISession session, int usuario)
    {
        var key = $"checkout:{usuario}";
        var token = session.GetString(key) ?? Guid.NewGuid().ToString("N");
        session.SetString(key, token);
        return token;
    }
    public async Task<List<LineaResumen>> Resumen(List<LineaCarrito> lineas)
    {
        var ids = lineas.Select(x => x.IdProducto).ToList();
        var productos = await db.Productos.Include(x => x.Categoria).Where(x => ids.Contains(x.IdProducto)).ToListAsync();
        return lineas.Select(x => {
            var p = productos.FirstOrDefault(p => p.IdProducto == x.IdProducto);
            return new LineaResumen { IdProducto = x.IdProducto, Nombre = p?.Nombre ?? "Producto retirado",
                Cantidad = x.Cantidad, Precio = p?.Precio ?? 0, Observaciones = x.Observaciones,
                Disponible = p != null && p.Disponible && p.Categoria.Activo };
        }).ToList();
    }
}
