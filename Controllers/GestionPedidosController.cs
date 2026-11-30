using System.Security.Claims;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;
using ProyectoDiseño.ViewsModels;

namespace ProyectoDiseño.Controllers;

[Authorize(Roles = "Cajero,Administrador")]
[AutoValidateAntiforgeryToken]
public class GestionPedidosController(AppDbContext db) : Controller
{
    // LISTADO DE PEDIDOS
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var pedidos = await db.Pedidos
            .AsNoTracking()
            .Include(p => p.UsuarioCliente)
            .Include(p => p.DetallesPedido)
            .OrderByDescending(p => p.Fecha)
            .Take(100)
            .ToListAsync();

        return View(pedidos);
    }

    // DETALLE DEL PEDIDO
    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await db.Pedidos
            .AsNoTracking()
            .Include(p => p.UsuarioCliente)
            .Include(p => p.Venta)
            .Include(p => p.DetallesPedido)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
            return NotFound();

        ViewBag.Cajas = await db.Cajas
            .AsNoTracking()
            .Where(c => c.Estado == "ABIERTA")
            .OrderByDescending(c => c.IdCaja)
            .ToListAsync();

        return View(pedido);
    }

    // CAMBIAR ESTADO DEL PEDIDO
    [HttpPost]
    public async Task<IActionResult> Estado(
        int id,
        string estado,
        string version)
    {
        var pedido = await db.Pedidos.FindAsync(id);

        if (pedido == null)
            return NotFound();

        if (Convert.ToBase64String(pedido.Version) != version)
        {
            TempData["Error"] =
                "El pedido cambió. Revisa el estado actualizado.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        bool valido = (pedido.Estado, estado) switch
        {
            ("REGISTRADO", "EN_COCINA") => true,

            ("EN_COCINA", "LISTO") => true,

            ("LISTO", "ENTREGADO") =>
                pedido.EstadoPago == "PAGADO" ||
                await db.Ventas.AnyAsync(v => v.IdPedido == id),

            ("REGISTRADO", "CANCELADO") =>
                pedido.EstadoPago == "PENDIENTE" &&
                !await db.Ventas.AnyAsync(v => v.IdPedido == id),

            _ => false
        };

        if (!valido)
        {
            TempData["Error"] =
                "Cambio no permitido. Para entregar confirma el pago; " +
                "para cancelar no debe haber pago ni operación por verificar.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        pedido.Estado = estado;

        try
        {
            await db.SaveChangesAsync();
            TempData["Mensaje"] = "Estado actualizado.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] =
                "Otro usuario actualizó el pedido. Revisa su estado.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    // CONFIRMAR PAGO Y REGISTRAR VENTA
    [HttpPost]
    public async Task<IActionResult> ConfirmarPago(
        int id,
        int idCaja,
        bool verificado,
        string version)
    {
        if (!verificado)
        {
            TempData["Error"] =
                "Confirma que verificaste la recepción del pago.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        await using var tx = await db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var pedido = await db.Pedidos
            .Include(p => p.DetallesPedido)
            .Include(p => p.Venta)
            .FirstOrDefaultAsync(p => p.IdPedido == id);

        if (pedido == null)
            return NotFound();

        if (pedido.Venta != null || pedido.EstadoPago == "PAGADO")
        {
            TempData["Mensaje"] = "Este pedido ya fue cobrado.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        if (pedido.Estado == "CANCELADO" ||
            Convert.ToBase64String(pedido.Version) != version)
        {
            TempData["Error"] = "El pedido cambió o fue cancelado.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        bool cajaAbierta = await db.Cajas.AnyAsync(
            c => c.IdCaja == idCaja && c.Estado == "ABIERTA");

        if (!cajaAbierta)
        {
            TempData["Error"] = "Selecciona una caja abierta.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        if (pedido.MedioPagoSolicitado == "YAPE" &&
            string.IsNullOrWhiteSpace(pedido.ReferenciaPago))
        {
            TempData["Error"] = "Falta el número de operación de Yape.";

            return RedirectToAction(nameof(Detalle), new { id });
        }

        decimal total = pedido.DetallesPedido.Sum(
            d => d.Cantidad * d.PrecioUnitario) + pedido.CostoDelivery;

        if (total <= 0 || total > 99999999.99m)
            return BadRequest("Importe no válido.");

        int idUsuario = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        db.Ventas.Add(new Venta
        {
            IdPedido = id,
            IdCaja = idCaja,
            IdCajero = idUsuario,
            Fecha = DateTime.Now,
            Total = total,
            MedioPago = pedido.MedioPagoSolicitado
        });

        pedido.EstadoPago = "PAGADO";

        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["Mensaje"] =
                "Pago confirmado y venta registrada en caja.";
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync();

            TempData["Error"] =
                "No se pudo registrar el cobro. Actualiza y comprueba " +
                "si ya fue procesado.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    // RECHAZAR UNA REFERENCIA DE YAPE NO CONFIRMADA
    [HttpPost]
    public async Task<IActionResult> RechazarYape(
        int id,
        string version)
    {
        var pedido = await db.Pedidos.FindAsync(id);

        if (pedido == null)
            return NotFound();

        if (pedido.EstadoPago != "POR_VERIFICAR" ||
            Convert.ToBase64String(pedido.Version) != version)
        {
            return BadRequest("El estado de pago cambió.");
        }

        pedido.EstadoPago = "PENDIENTE";
        pedido.ReferenciaPago = null;

        try
        {
            await db.SaveChangesAsync();

            TempData["Mensaje"] =
                "Operación no confirmada. El cliente puede enviar " +
                "una nueva referencia.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] =
                "El pedido cambió. Actualiza la página.";
        }

        return RedirectToAction(nameof(Detalle), new { id });
    }

    // ABRIR CAJA
    [HttpPost]
    public async Task<IActionResult> AbrirCaja(decimal saldoInicial)
    {
        if (!ModelState.IsValid ||
            saldoInicial < 0 ||
            saldoInicial > 99999999.99m)
        {
            return BadRequest("Saldo inicial no válido.");
        }

        int idUsuario = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await using var tx = await db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        bool yaTieneCaja = await db.Cajas.AnyAsync(
            c => c.IdUsuarioApertura == idUsuario &&
                 c.Estado == "ABIERTA");

        if (!yaTieneCaja)
        {
            db.Cajas.Add(new Caja
            {
                IdUsuarioApertura = idUsuario,
                SaldoInicial = saldoInicial,
                FechaApertura = DateTime.Now,
                Estado = "ABIERTA"
            });

            await db.SaveChangesAsync();
        }

        await tx.CommitAsync();

        TempData["Mensaje"] =
            "Tu caja está abierta y disponible para registrar cobros.";

        return RedirectToAction(nameof(Index));
    }

    // CALCULAR EL RESUMEN PARA EL CIERRE
    private async Task<CerrarCajaViewModel> ResumenCaja(Caja caja)
    {
        var ventas = await db.Ventas
            .Where(v => v.IdCaja == caja.IdCaja)
            .GroupBy(v => v.MedioPago)
            .Select(g => new
            {
                Medio = g.Key,
                Total = g.Sum(v => v.Total)
            })
            .ToListAsync();

        var movimientos = await db.MovimientosCaja
            .Where(m => m.IdCaja == caja.IdCaja)
            .GroupBy(m => m.Tipo)
            .Select(g => new
            {
                Tipo = g.Key,
                Total = g.Sum(m => m.Monto)
            })
            .ToListAsync();

        var model = new CerrarCajaViewModel
        {
            IdCaja = caja.IdCaja,
            SaldoInicial = caja.SaldoInicial,

            VentasEfectivo = ventas
                .Where(v => v.Medio == "EFECTIVO")
                .Sum(v => v.Total),

            VentasYape = ventas
                .Where(v => v.Medio == "YAPE")
                .Sum(v => v.Total),

            VentasTarjeta = ventas
                .Where(v => v.Medio == "TARJETA")
                .Sum(v => v.Total),

            Ingresos = movimientos
                .Where(m => m.Tipo == "INGRESO")
                .Sum(m => m.Total),

            Egresos = movimientos
                .Where(m => m.Tipo == "EGRESO")
                .Sum(m => m.Total)
        };

        model.EsperadoMostrado = model.EfectivoEsperado;

        return model;
    }

    // MOSTRAR EL FORMULARIO DE CIERRE
    [HttpGet]
    public async Task<IActionResult> CerrarCaja()
    {
        int idUsuario = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var caja = await db.Cajas
            .AsNoTracking()
            .Where(c => c.IdUsuarioApertura == idUsuario &&
                        c.Estado == "ABIERTA")
            .OrderByDescending(c => c.IdCaja)
            .FirstOrDefaultAsync();

        if (caja == null)
        {
            TempData["Error"] = "No tienes una caja abierta.";

            return RedirectToAction(nameof(Index));
        }

        return View(await ResumenCaja(caja));
    }

    // GUARDAR EL CIERRE DE CAJA
    [HttpPost]
    public async Task<IActionResult> CerrarCaja(
        CerrarCajaViewModel model)
    {
        int idUsuario = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await using var tx = await db.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        // Bloquear la caja durante la comprobación y el cierre.
        var caja = await db.Cajas
            .FromSqlInterpolated($@"
                SELECT *
                FROM dbo.Cajas WITH (UPDLOCK, HOLDLOCK)
                WHERE IdCaja = {model.IdCaja}")
            .SingleOrDefaultAsync();

        if (caja == null)
            return NotFound();

        // Solo cerrar la caja que abrió el usuario.
        if (caja.IdUsuarioApertura != idUsuario)
            return Forbid();

        if (caja.Estado != "ABIERTA")
        {
            TempData["Error"] = "Esta caja ya está cerrada.";

            return RedirectToAction(nameof(Index));
        }

        // Recalcular desde la base de datos.
        var resumen = await ResumenCaja(caja);
        resumen.EfectivoContado = model.EfectivoContado;

        if (model.EsperadoMostrado != resumen.EfectivoEsperado)
        {
            ModelState.AddModelError(
                string.Empty,
                "Hubo movimientos nuevos. Revisa el resumen actualizado " +
                "y confirma otra vez.");

            ModelState.Remove(nameof(model.EsperadoMostrado));
        }

        if (!ModelState.IsValid)
        {
            await tx.RollbackAsync();
            return View(resumen);
        }

        caja.EfectivoContado = model.EfectivoContado!.Value;
        caja.FechaCierre = DateTime.Now;
        caja.IdUsuarioCierre = idUsuario;
        caja.Estado = "CERRADA";

        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync();

            TempData["Error"] =
                "No se pudo cerrar la caja. Actualiza y revisa su estado " +
                "antes de intentarlo nuevamente.";

            return RedirectToAction(nameof(Index));
        }

        decimal diferencia =
            caja.EfectivoContado.Value - resumen.EfectivoEsperado;

        TempData["Mensaje"] =
            $"Caja #{caja.IdCaja} cerrada. " +
            $"Diferencia de efectivo: S/ {diferencia:N2}.";

        return RedirectToAction(nameof(Index));
    }
}