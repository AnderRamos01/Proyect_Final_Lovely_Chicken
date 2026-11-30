using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;
using ProyectoDiseño.ViewsModels;
using System.Security.Claims;

namespace ProyectoDiseño.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // Mostrar el formulario.
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            return View(new LoginViewsModels());
        }

        // Validar las credenciales.
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewsModels model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var correo = model.Correo.Trim().ToLowerInvariant();

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == correo);

            if (usuario == null ||
                !usuario.Activo ||
                string.IsNullOrWhiteSpace(usuario.PasswordHash))
            {
                ModelState.AddModelError(
                    string.Empty, "Correo o contraseña incorrectos.");

                return View(model);
            }

            var hasher = new PasswordHasher<Usuario>();

            var resultado = hasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                model.Password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    string.Empty, "Correo o contraseña incorrectos.");

                return View(model);
            }

            // Comprobar que la cuenta pertenece al modo seleccionado.
            if (usuario.Rol == null ||
                usuario.Rol.NomRol != model.ModoAcceso)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Tu cuenta no tiene permiso para ingresar en el modo seleccionado.");

                return View(model);
            }

            // Actualizar el hash si requiere un formato más reciente.
            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.PasswordHash = hasher.HashPassword(
                    usuario, model.Password);

                await _context.SaveChangesAsync();
            }

            // Datos que identifican al usuario durante su sesión.
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    $"{usuario.Nombres} {usuario.Apellidos}"),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol.NomRol)
            };

            var identidad = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identidad);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = false
                });

            return usuario.Rol.NomRol switch
            {
                "Administrador" => RedirectToAction("Index", "Administrador"),
                "Cajero" => RedirectToAction("Index", "GestionPedidos"),
                "Cocina" => RedirectToAction("Index", "Cocina"),
                "Mesero" => RedirectToAction("Index", "Mesero"),
                _ => RedirectToAction("Index", "Cliente")
            };
        }

        // Mostrar el formulario de registro.
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        // Guardar la cuenta en la base de datos.
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var correo = model.Correo.Trim().ToLowerInvariant();

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.Correo == correo);

            if (existe)
            {
                ModelState.AddModelError(
                    nameof(model.Correo),
                    "Este correo ya está registrado.");

                return View(model);
            }

            var rolCliente = await _context.Roles
                .FirstOrDefaultAsync(r => r.NomRol == "Cliente");

            if (rolCliente == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se encontró el rol Cliente en la base de datos.");

                return View(model);
            }

            var usuario = new Usuario
            {
                Nombres = model.Nombres.Trim(),
                Apellidos = model.Apellidos.Trim(),
                Correo = correo,
                IdRol = rolCliente.IdRol,
                Activo = true,
                FechaRegistro = DateTime.Now
            };

            // Guardar la contraseña como hash.
            var hasher = new PasswordHasher<Usuario>();

            usuario.PasswordHash = hasher.HashPassword(
                usuario, model.Password);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Cuenta creada correctamente. Ya puedes iniciar sesión.";

            return RedirectToAction(nameof(Index));
        }

        // Cerrar la sesión mediante un formulario POST.
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarSesion()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                "No tienes permiso para realizar esta operación.");
        }
    }
}