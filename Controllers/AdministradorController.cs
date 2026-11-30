using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;
using ProyectoDiseño.ViewsModels;
using System.Text.RegularExpressions;

namespace ProyectoDiseño.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdministradorController : Controller
    {
        private readonly AppDbContext _context;

        public AdministradorController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;
            var manana = hoy.AddDays(1);

            var model = new PanelAdministradorViewModel
            {
                VentasHoy = await _context.Ventas
                    .Where(v => v.Fecha >= hoy && v.Fecha < manana)
                    .SumAsync(v => (decimal?)v.Total) ?? 0m,

                PedidosPendientes = await _context.Pedidos
                    .CountAsync(p =>
                        p.Estado == "REGISTRADO" ||
                        p.Estado == "EN_COCINA" ||
                        p.Estado == "LISTO"),

                // Mesas con pedidos que todavía no se entregan.
                MesasOcupadas = await _context.Pedidos
                    .Where(p =>
                        p.IdMesa != null &&
                        (p.Estado == "REGISTRADO" ||
                         p.Estado == "EN_COCINA" ||
                         p.Estado == "LISTO"))
                    .Select(p => p.IdMesa)
                    .Distinct()
                    .CountAsync(),

                CajasAbiertas = await _context.Cajas
                    .CountAsync(c => c.Estado == "ABIERTA"),

                ProductosRegistrados = await _context.Productos
                    .CountAsync(),

                InsumosBajos = await _context.Insumos
                    .CountAsync(i =>
                        i.Activo &&
                        i.StockActual <= i.StockMinimo)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearPersonal(
        string nombres,
        string apellidos,
        string correo,
        string password,
        string rol)
        {
            if (string.IsNullOrWhiteSpace(nombres) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(rol))
            {
                TempData["Error"] = "Todos los campos son obligatorios para registrar personal.";
                return RedirectToAction(nameof(Index));
            }

            var soloLetrasRegex = new Regex(@"^[\p{L}\s'\-]+$");

            if (!soloLetrasRegex.IsMatch(nombres.Trim()) || !soloLetrasRegex.IsMatch(apellidos.Trim()))
            {
                TempData["Error"] = "Nombres y apellidos solo pueden contener letras.";
                return RedirectToAction(nameof(Index));
            }

            if (rol != "Cocina" && rol != "Cajero")
            {
                TempData["Error"] = "Solo se permite registrar personal con rol Cocina o Cajero.";
                return RedirectToAction(nameof(Index));
            }

            if (password.Length < 6)
            {
                TempData["Error"] = "La contraseña debe tener al menos 6 caracteres.";
                return RedirectToAction(nameof(Index));
            }

            var correoNormalizado = correo.Trim().ToLowerInvariant();

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.Correo == correoNormalizado);

            if (existe)
            {
                TempData["Error"] = "Ya existe un usuario registrado con ese correo.";
                return RedirectToAction(nameof(Index));
            }

            var rolEncontrado = await _context.Roles
                .FirstOrDefaultAsync(r => r.NomRol == rol);

            if (rolEncontrado == null)
            {
                TempData["Error"] = $"No se encontró el rol {rol} en la base de datos.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = new Usuario
            {
                Nombres = nombres.Trim(),
                Apellidos = apellidos.Trim(),
                Correo = correoNormalizado,
                IdRol = rolEncontrado.IdRol,
                Activo = true,
                FechaRegistro = DateTime.Now
            };

            var hasher = new PasswordHasher<Usuario>();
            usuario.PasswordHash = hasher.HashPassword(usuario, password);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Cuenta de {rol} creada correctamente para {usuario.Correo}.";
            return RedirectToAction(nameof(Index));
        }

        // LISTAR MESAS (ordenado por número)
        public async Task<IActionResult> Mesas()
        {
            var mesas = await _context.Mesas
                .AsNoTracking()
                .OrderBy(m => m.Numero)
                .ToListAsync();

            return View(mesas);
        }

        // REGISTRAR NUEVA MESA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearMesa(int numero, int capacidad)
        {
            if (numero < 1 || capacidad < 1)
            {
                TempData["Error"] = "Ingresa un número de mesa y capacidad válidos (mayores a 0).";
                return RedirectToAction(nameof(Mesas));
            }

            var existe = await _context.Mesas.AnyAsync(m => m.Numero == numero);
            if (existe)
            {
                TempData["Error"] = $"Ya existe una mesa con el número {numero}.";
                return RedirectToAction(nameof(Mesas));
            }

            var mesa = new Mesa
            {
                Numero = numero,
                Capacidad = capacidad,
                Activa = true,
                Estado = "DISPONIBLE"
            };

            _context.Mesas.Add(mesa);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Mesa #{numero} registrada como DISPONIBLE.";
            return RedirectToAction(nameof(Mesas));
        }

        // CAMBIAR ESTADO MANUALMENTE (OCUPAR / LIBERAR)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstadoMesa(int idMesa, string nuevoEstado)
        {
            if (nuevoEstado != "DISPONIBLE" && nuevoEstado != "OCUPADA")
            {
                TempData["Error"] = "El estado solicitado no es válido. Selecciona DISPONIBLE u OCUPADA.";
                return RedirectToAction(nameof(Mesas));
            }

            var mesa = await _context.Mesas.FindAsync(idMesa);
            if (mesa == null) return NotFound();

            mesa.Estado = nuevoEstado;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Mesa #{mesa.Numero} ahora está {(nuevoEstado == "DISPONIBLE" ? "DISPONIBLE" : "OCUPADA")}.";
            return RedirectToAction(nameof(Mesas));
        }
    }
}
