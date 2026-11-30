using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;

namespace ProyectoDiseño.Controllers
{
    [Authorize(Roles = "Administrador")] // Solo el Administrador puede gestionar usuarios
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;

        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        // Listado de usuarios
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Rol)
                .ToListAsync();
            return View(usuarios);
        }

        // Vista GET para registrar nuevo usuario/empleado
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Carga TODOS los roles de la BD (Administrador, Cajero, Mozo, Cocina, Cliente)
            ViewBag.IdRol = new SelectList(await _context.Roles.ToListAsync(), "IdRol", "NomRol");
            return View();
        }

        // Acción POST para guardar el usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Si hay error de validación, recarga los roles
            ViewBag.IdRol = new SelectList(await _context.Roles.ToListAsync(), "IdRol", "NomRol", usuario.IdRol);
            return View(usuario);
        }
    }
}