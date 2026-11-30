using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;
using ProyectoDiseño.Services;
using ProyectoDiseño.ViewsModels;

namespace ProyectoDiseño.Controllers;

[Authorize(Roles = "Cliente")]
[AutoValidateAntiforgeryToken]
public class ClienteController(AppDbContext db, CarritoService carrito, IOptions<TiendaOptions> opciones) : Controller
{
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private TiendaOptions Tienda => opciones.Value;

    public async Task<IActionResult> Index(string? buscar, int? categoria)
    {
        var query = db.Productos.AsNoTracking().Include(p => p.Categoria)
            .Where(p => p.Disponible && p.Categoria.Activo);
        if (!string.IsNullOrWhiteSpace(buscar)) query = query.Where(p => p.Nombre.Contains(buscar));
        if (categoria.HasValue) query = query.Where(p => p.IdCategoria == categoria);
        return View(new CartaViewModel
        {
            Productos = await query.OrderBy(p => p.Nombre).ToListAsync(),
            Categorias = await db.Categorias.Where(c => c.Activo).OrderBy(c => c.Nombre).ToListAsync(),
            Buscar = buscar,
            Categoria = categoria,
            CantidadCarrito = carrito.Leer(HttpContext.Session, UsuarioId).Sum(x => x.Cantidad),
            PedidosActivos = await db.Pedidos.CountAsync(p => p.IdUsuarioCliente == UsuarioId && p.Estado != "ENTREGADO" && p.Estado != "CANCELADO")
        });
    }

    [HttpPost]
    public async Task<IActionResult> Agregar(int id, int cantidad = 1)
    {
        if (cantidad < 1 || cantidad > 20 || !await db.Productos.AnyAsync(p => p.IdProducto == id && p.Disponible && p.Categoria.Activo))
            return BadRequest("Producto o cantidad no válidos.");
        var lineas = carrito.Leer(HttpContext.Session, UsuarioId);
        var linea = lineas.FirstOrDefault(x => x.IdProducto == id);
        if (linea != null) linea.Cantidad = Math.Min(20, linea.Cantidad + cantidad);
        else
        {
            if (lineas.Count >= 50)
            {
                TempData["Error"] = "El carrito admite hasta 50 productos distintos.";
                return RedirectToAction(nameof(Carrito));
            }
            lineas.Add(new LineaCarrito { IdProducto = id, Cantidad = cantidad });
        }
        carrito.Guardar(HttpContext.Session, UsuarioId, lineas);
        TempData["Mensaje"] = "Producto añadido a tu carrito.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Actualizar(int id, int cantidad, string? observaciones)
    {
        if (cantidad < 0 || cantidad > 20 || observaciones?.Length > 250) return BadRequest("Revisa la cantidad y las observaciones.");
        var lineas = carrito.Leer(HttpContext.Session, UsuarioId);
        var linea = lineas.FirstOrDefault(x => x.IdProducto == id);
        if (linea != null)
        {
            if (cantidad == 0)
            {
                lineas.Remove(linea);
                TempData["Mensaje"] = "Producto retirado del carrito.";
            }
            else
            {
                linea.Cantidad = cantidad;
                linea.Observaciones = observaciones?.Trim();
                TempData["Mensaje"] = "Carrito actualizado.";
            }
        }
        carrito.Guardar(HttpContext.Session, UsuarioId, lineas);
        return RedirectToAction(nameof(Carrito));
    }

    [HttpPost]
    public IActionResult Quitar(int id)
    {
        var lineas = carrito.Leer(HttpContext.Session, UsuarioId);
        var linea = lineas.FirstOrDefault(x => x.IdProducto == id);
        if (linea != null)
        {
            lineas.Remove(linea);
            carrito.Guardar(HttpContext.Session, UsuarioId, lineas);
            TempData["Mensaje"] = "Producto retirado del carrito.";
        }
        return RedirectToAction(nameof(Carrito));
    }

    private async Task Preparar(CheckoutViewModel model)
    {
        model.Lineas = await carrito.Resumen(carrito.Leer(HttpContext.Session, UsuarioId));
        model.TarifaDelivery = Tienda.TarifaDelivery;
        model.DeliveryHabilitado = Tienda.DeliveryHabilitado;
        model.YapeHabilitado = Tienda.YapeDisponible;
        model.PosDelivery = Tienda.PosDelivery;
        model.MesasDisponibles = await db.Mesas
            .AsNoTracking()
            .Where(m => m.Activa && m.Estado == "DISPONIBLE")
            .OrderBy(m => m.Numero)
            .ToListAsync();
    }

    public async Task<IActionResult> Carrito()
    {
        var usuario = await db.Usuarios.FindAsync(UsuarioId);
        if (usuario == null || !usuario.Activo) return Forbid();
        var model = new CheckoutViewModel
        {
            Telefono = usuario.Telefono ?? "",
            Direccion = usuario.Direccion,
            Referencia = usuario.ReferenciaDireccion,
            Token = carrito.Token(HttpContext.Session, UsuarioId)
        };
        await Preparar(model);
        model.TotalMostrado = model.Total;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Confirmar(CheckoutViewModel model)
    {
        // Un mismo formulario no puede generar dos pedidos.
        var existente = await db.Pedidos.FirstOrDefaultAsync(p => p.TokenConfirmacion == model.Token && p.IdUsuarioCliente == UsuarioId);
        if (existente != null) return RedirectToAction(nameof(Detalle), new { id = existente.IdPedido });
        if (string.IsNullOrEmpty(model.Token) || model.Token != HttpContext.Session.GetString($"checkout:{UsuarioId}"))
            return BadRequest("El carrito cambió o expiró. Ábrelo de nuevo antes de confirmar.");

        await Preparar(model);
        if (!await db.Usuarios.AnyAsync(u => u.IdUsuario == UsuarioId && u.Activo)) return Forbid();
        if (model.Lineas.Count == 0) ModelState.AddModelError("", "Tu carrito está vacío.");
        if (model.Lineas.Any(x => !x.Disponible || x.Cantidad < 1 || x.Cantidad > 20))
            ModelState.AddModelError("", "Un producto ya no está disponible. Retíralo del carrito.");

        Mesa? mesaSeleccionada = null;
        if (model.TipoAtencion == "SALON")
        {
            if (!model.IdMesa.HasValue)
            {
                ModelState.AddModelError(nameof(model.IdMesa), "Selecciona una mesa disponible para comer en el salón.");
            }
            else
            {
                mesaSeleccionada = await db.Mesas
                    .FirstOrDefaultAsync(m => m.IdMesa == model.IdMesa.Value && m.Activa && m.Estado == "DISPONIBLE");
                if (mesaSeleccionada == null)
                {
                    ModelState.AddModelError(nameof(model.IdMesa), "La mesa elegida ya fue ocupada o no está disponible.");
                }
            }
        }

        if (model.TipoAtencion == "DELIVERY")
        {
            if (!Tienda.DeliveryHabilitado) ModelState.AddModelError("", "El delivery todavía no está habilitado.");
            if (string.IsNullOrWhiteSpace(model.Direccion)) ModelState.AddModelError(nameof(model.Direccion), "Ingresa la dirección de entrega.");
            if (model.MedioPago == "TARJETA" && !Tienda.PosDelivery) ModelState.AddModelError("", "El pago con tarjeta está disponible solo al recoger en el local.");
        }

        if (model.MedioPago == "YAPE" && !Tienda.YapeDisponible) ModelState.AddModelError("", "Yape todavía no está habilitado.");
        if (model.Total <= 0 || model.Total > 99999999.99m) ModelState.AddModelError("", "El importe del pedido no es válido.");
        if (model.TotalMostrado != model.Total)
        {
            ModelState.AddModelError("", "El total cambió. Revisa el nuevo importe y confirma otra vez.");
            ModelState.Remove(nameof(model.TotalMostrado));
            model.TotalMostrado = model.Total;
        }

        if (!ModelState.IsValid)
        {
            await Preparar(model);
            return View("Carrito", model);
        }

        if (mesaSeleccionada != null)
        {
            mesaSeleccionada.Estado = "OCUPADA";
        }

        var pedido = new Pedido
        {
            IdUsuarioRegistro = UsuarioId,
            IdUsuarioCliente = UsuarioId,
            TipoAtencion = model.TipoAtencion,
            IdMesa = model.TipoAtencion == "SALON" ? model.IdMesa : null,
            Estado = "REGISTRADO",
            Fecha = DateTime.Now,
            DireccionEntrega = model.TipoAtencion == "DELIVERY" ? model.Direccion?.Trim() : null,
            ReferenciaEntrega = model.TipoAtencion == "DELIVERY" ? model.Referencia?.Trim() : null,
            TelefonoContacto = model.Telefono.Trim(),
            CostoDelivery = model.TipoAtencion == "DELIVERY" ? Tienda.TarifaDelivery : 0,
            MedioPagoSolicitado = model.MedioPago,
            EstadoPago = "PENDIENTE",
            TokenConfirmacion = model.Token,
            DetallesPedido = model.Lineas.Select(x => new DetallePedido
            {
                IdProducto = x.IdProducto,
                Cantidad = x.Cantidad,
                PrecioUnitario = x.Precio,
                Observaciones = x.Observaciones
            }).ToList()
        };

        db.Pedidos.Add(pedido);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException sql && (sql.Number == 2601 || sql.Number == 2627))
        {
            var repetido = await db.Pedidos.AsNoTracking().FirstOrDefaultAsync(p => p.TokenConfirmacion == model.Token && p.IdUsuarioCliente == UsuarioId);
            if (repetido == null) throw;
            carrito.Guardar(HttpContext.Session, UsuarioId, []);
            return RedirectToAction(nameof(Detalle), new { id = repetido.IdPedido });
        }

        carrito.Guardar(HttpContext.Session, UsuarioId, []);
        TempData["Mensaje"] = mesaSeleccionada != null
            ? $"Pedido enviado y Mesa #{mesaSeleccionada.Numero} marcada como OCUPADA."
            : "Pedido enviado a administración. Puedes consultar aquí su avance.";
        return RedirectToAction(nameof(Detalle), new { id = pedido.IdPedido });
    }

    public async Task<IActionResult> Pedidos() => View(await db.Pedidos.AsNoTracking().Include(p => p.DetallesPedido)
        .Where(p => p.IdUsuarioCliente == UsuarioId).OrderByDescending(p => p.Fecha).Take(100).ToListAsync());

    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await db.Pedidos.AsNoTracking().Include(p => p.DetallesPedido).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.IdPedido == id && p.IdUsuarioCliente == UsuarioId);
        return pedido == null ? NotFound() : View(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> InformarYape(int id, string? referencia)
    {
        var pedido = await db.Pedidos.FirstOrDefaultAsync(p => p.IdPedido == id && p.IdUsuarioCliente == UsuarioId);
        if (pedido == null) return NotFound();
        if (pedido.MedioPagoSolicitado != "YAPE" || pedido.EstadoPago == "PAGADO" || pedido.Estado == "CANCELADO") return BadRequest();
        if (string.IsNullOrWhiteSpace(referencia) || referencia.Length > 80)
        {
            TempData["Error"] = "Ingresa un número de operación válido.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        pedido.ReferenciaPago = referencia.Trim();
        pedido.EstadoPago = "POR_VERIFICAR";
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "El pedido cambió. Revisa su estado antes de volver a enviar.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        TempData["Mensaje"] = "Operación enviada. El cajero verificará la recepción del dinero; todavía no se considera pagado.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    public async Task<IActionResult> Perfil()
    {
        var u = await db.Usuarios.FindAsync(UsuarioId);
        if (u == null) return NotFound();
        return View(new PerfilViewModel
        {
            Nombres = u.Nombres,
            Apellidos = u.Apellidos,
            Telefono = u.Telefono,
            Direccion = u.Direccion,
            ReferenciaDireccion = u.ReferenciaDireccion
        });
    }

    [HttpPost]
    public async Task<IActionResult> Perfil(PerfilViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var u = await db.Usuarios.FindAsync(UsuarioId);
        if (u == null || !u.Activo) return Forbid();
        u.Nombres = model.Nombres.Trim();
        u.Apellidos = model.Apellidos.Trim();
        u.Telefono = model.Telefono?.Trim();
        u.Direccion = model.Direccion?.Trim();
        u.ReferenciaDireccion = model.ReferenciaDireccion?.Trim();
        await db.SaveChangesAsync();
        TempData["Mensaje"] = "Datos actualizados. El nombre de la sesión se renovará al volver a ingresar.";
        return RedirectToAction(nameof(Perfil));
    }
}