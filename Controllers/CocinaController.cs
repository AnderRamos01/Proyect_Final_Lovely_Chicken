using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;

namespace ProyectoDiseño.Controllers
{
    [Authorize(Roles = "Cocina,Administrador")]
    public class CocinaController : Controller
    {
        private readonly AppDbContext _context;

        public CocinaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Mesa)
                .Include(p => p.DetallesPedido)
                    .ThenInclude(d => d.Producto)
                .Where(p => p.Estado == "REGISTRADO" || p.Estado == "EN_COCINA")
                .OrderBy(p => p.Fecha)
                .ToListAsync();

            return View(pedidos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int idPedido, string nuevoEstado, string version)
        {
            if (nuevoEstado != "EN_COCINA" && nuevoEstado != "LISTO")
            {
                TempData["Error"] = "Transición de estado no permitida para cocina.";
                return RedirectToAction(nameof(Index));
            }

            var pedido = await _context.Pedidos.FirstOrDefaultAsync(p => p.IdPedido == idPedido);
            if (pedido == null)
            {
                TempData["Error"] = "El pedido no existe.";
                return RedirectToAction(nameof(Index));
            }

            bool transicionValida = (pedido.Estado, nuevoEstado) switch
            {
                ("REGISTRADO", "EN_COCINA") => true,
                ("EN_COCINA", "LISTO") => true,
                _ => false
            };

            if (!transicionValida)
            {
                TempData["Error"] = $"No se puede cambiar el pedido #{idPedido} de {pedido.Estado} a {nuevoEstado}.";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(version))
            {
                _context.Entry(pedido).Property(p => p.Version).OriginalValue = Convert.FromBase64String(version);
            }

            pedido.Estado = nuevoEstado;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Pedido #{idPedido} actualizado a {nuevoEstado.Replace("_", " ")}.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Error"] = "El pedido fue modificado por otro usuario. Se actualizó la bandeja.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
