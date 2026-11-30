using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;

namespace ProyectoDiseño.Controllers;

[Authorize(Roles = "Mesero,Administrador")]
[AutoValidateAntiforgeryToken]
public class MeseroController(AppDbContext db) : Controller
{
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // LISTADO DE PEDIDOS ACTIVOS PARA EL MESERO
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pedidos = await db.Pedidos
            .AsNoTracking()
            .Include(p => p.Mesa)
            .Include(p => p.UsuarioCliente)
            .Include(p => p.DetallesPedido)
                .ThenInclude(d => d.Producto)
            .Where(p => p.Estado != "ENTREGADO" && p.Estado != "CANCELADO")
            .OrderByDescending(p => p.Fecha)
            .Take(100)
            .ToListAsync();

        return View(pedidos);
    }

    // FORMULARIO DE EDICIÓN DE PEDIDO
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var pedido = await db.Pedidos
            .AsNoTracking()
            .Include(p => p.Mesa)
            .Include(p => p.DetallesPedido)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
            return NotFound();

        if (pedido.Estado is "ENTREGADO" or "CANCELADO" || pedido.EstadoPago == "PAGADO")
        {
            TempData["Error"] = $"El pedido #{id} ya no se puede editar (Estado: {pedido.Estado}, Pago: {pedido.EstadoPago}).";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Mesas = await db.Mesas
            .AsNoTracking()
            .Where(m => m.Activa && (m.Estado == "DISPONIBLE" || m.IdMesa == pedido.IdMesa))
            .OrderBy(m => m.Numero)
            .ToListAsync();

        return View(pedido);
    }

    // GUARDAR CAMBIOS DEL PEDIDO (CANTIDADES, OBSERVACIONES, MESA/ATENCIÓN)
    [HttpPost]
    public async Task<IActionResult> Editar(
        int id,
        string tipoAtencion,
        int? idMesa,
        string telefonoContacto,
        string version,
        int[] detalleIds,
        int[] cantidades,
        string?[] observaciones)
    {
        var pedido = await db.Pedidos
            .Include(p => p.DetallesPedido)
            .Include(p => p.Venta)
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
            return NotFound();

        if (Convert.ToBase64String(pedido.Version) != version)
        {
            TempData["Error"] = "El pedido fue modificado por otro usuario. Actualiza e inténtalo de nuevo.";
            return RedirectToAction(nameof(Editar), new { id });
        }

        if (pedido.Estado is "ENTREGADO" or "CANCELADO" || pedido.EstadoPago == "PAGADO" || pedido.Venta != null)
        {
            TempData["Error"] = "No se puede editar un pedido entregado, cancelado o pagado.";
            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(telefonoContacto) || telefonoContacto.Trim().Length < 7)
        {
            TempData["Error"] = "Ingresa un teléfono de contacto válido.";
            return RedirectToAction(nameof(Editar), new { id });
        }

        int? mesaAnteriorId = pedido.IdMesa;
        if (tipoAtencion == "SALON")
        {
            if (!idMesa.HasValue)
            {
                TempData["Error"] = "Selecciona una mesa para atención en salón.";
                return RedirectToAction(nameof(Editar), new { id });
            }

            var mesaNueva = await db.Mesas.FirstOrDefaultAsync(m => m.IdMesa == idMesa.Value && m.Activa);
            if (mesaNueva == null || (mesaNueva.Estado != "DISPONIBLE" && mesaNueva.IdMesa != mesaAnteriorId))
            {
                TempData["Error"] = "La mesa seleccionada no está disponible.";
                return RedirectToAction(nameof(Editar), new { id });
            }

            pedido.TipoAtencion = "SALON";
            pedido.IdMesa = mesaNueva.IdMesa;
            pedido.CostoDelivery = 0m;
            pedido.DireccionEntrega = null;
            pedido.ReferenciaEntrega = null;
            mesaNueva.Estado = "OCUPADA";
        }
        else if (tipoAtencion == "PARA_LLEVAR")
        {
            pedido.TipoAtencion = "PARA_LLEVAR";
            pedido.IdMesa = null;
            pedido.CostoDelivery = 0m;
            pedido.DireccionEntrega = null;
            pedido.ReferenciaEntrega = null;
        }
        else
        {
            TempData["Error"] = "Tipo de atención no válido para edición de mesero.";
            return RedirectToAction(nameof(Editar), new { id });
        }

        var detallesAEliminar = new List<DetallePedido>();
        for (int i = 0; i < detalleIds.Length; i++)
        {
            var detalle = pedido.DetallesPedido.FirstOrDefault(d => d.IdDetallePedido == detalleIds[i]);
            if (detalle == null) continue;

            int cant = i < cantidades.Length ? cantidades[i] : detalle.Cantidad;
            string? obs = i < observaciones.Length ? observaciones[i]?.Trim() : detalle.Observaciones;

            if (cant <= 0)
            {
                detallesAEliminar.Add(detalle);
            }
            else if (cant <= 20)
            {
                detalle.Cantidad = cant;
                detalle.Observaciones = obs;
            }
        }

        foreach (var elim in detallesAEliminar)
        {
            pedido.DetallesPedido.Remove(elim);
            db.DetallesPedido.Remove(elim);
        }

        if (pedido.DetallesPedido.Count == 0)
        {
            TempData["Error"] = "Un pedido debe tener al menos un producto. Si deseas anularlo, usa la opción Eliminar.";
            return RedirectToAction(nameof(Editar), new { id });
        }

        pedido.TelefonoContacto = telefonoContacto.Trim();

        if (mesaAnteriorId.HasValue && mesaAnteriorId != pedido.IdMesa)
        {
            var mesaVieja = await db.Mesas.FindAsync(mesaAnteriorId.Value);
            if (mesaVieja != null)
            {
                bool tieneOtrosPedidos = await db.Pedidos.AnyAsync(p =>
                    p.IdPedido != pedido.IdPedido &&
                    p.IdMesa == mesaVieja.IdMesa &&
                    p.Estado != "ENTREGADO" &&
                    p.Estado != "CANCELADO");

                if (!tieneOtrosPedidos)
                    mesaVieja.Estado = "DISPONIBLE";
            }
        }

        try
        {
            await db.SaveChangesAsync();
            TempData["Mensaje"] = $"Pedido #{pedido.IdPedido} actualizado correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Otro usuario modificó el pedido al mismo tiempo.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ELIMINAR / CANCELAR PEDIDO (ANTES DE COBRAR O ENTREGAR)
    [HttpPost]
    public async Task<IActionResult> Eliminar(int id, string version)
    {
        var pedido = await db.Pedidos
            .Include(p => p.Venta)
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
            return NotFound();

        if (Convert.ToBase64String(pedido.Version) != version)
        {
            TempData["Error"] = "El pedido cambió recientemente. Recarga la lista.";
            return RedirectToAction(nameof(Index));
        }

        if (pedido.Venta != null || pedido.EstadoPago == "PAGADO" || pedido.Estado == "ENTREGADO")
        {
            TempData["Error"] = $"No se puede eliminar el pedido #{id} porque ya está pagado o entregado.";
            return RedirectToAction(nameof(Index));
        }

        pedido.Estado = "CANCELADO";

        if (pedido.IdMesa.HasValue)
        {
            var mesa = await db.Mesas.FindAsync(pedido.IdMesa.Value);
            if (mesa != null)
            {
                bool tieneOtrosPedidos = await db.Pedidos.AnyAsync(p =>
                    p.IdPedido != pedido.IdPedido &&
                    p.IdMesa == mesa.IdMesa &&
                    p.Estado != "ENTREGADO" &&
                    p.Estado != "CANCELADO");

                if (!tieneOtrosPedidos)
                    mesa.Estado = "DISPONIBLE";
            }
        }

        try
        {
            await db.SaveChangesAsync();
            TempData["Mensaje"] = $"Pedido #{pedido.IdPedido} eliminado/cancelado correctamente.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "El pedido fue modificado por otro usuario.";
        }

        return RedirectToAction(nameof(Index));
    }
}
