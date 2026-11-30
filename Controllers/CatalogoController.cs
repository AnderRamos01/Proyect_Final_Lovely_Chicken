using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Data;
using ProyectoDiseño.Models;
using ProyectoDiseño.ViewsModels;
using System.Text.RegularExpressions;

namespace ProyectoDiseño.Controllers;

[Authorize(Roles = "Administrador")]
[AutoValidateAntiforgeryToken]
public class CatalogoController(
    AppDbContext db,
    IWebHostEnvironment entorno) : Controller
{
    // Mostrar los productos.
    public async Task<IActionResult> Index()
    {
        var productos = await db.Productos
            .Include(p => p.Categoria)
            .OrderBy(p => p.Nombre)
            .ToListAsync();

        return View(productos);
    }

    // Mostrar el formulario para crear o editar.
    [HttpGet]
    public async Task<IActionResult> Editar(int? id)
    {
        var model = new ProductoFormulario();

        if (id.HasValue)
        {
            var producto = await db.Productos.FindAsync(id.Value);

            if (producto == null)
                return NotFound();

            model = new ProductoFormulario
            {
                IdProducto = producto.IdProducto,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                IdCategoria = producto.IdCategoria,
                Disponible = producto.Disponible,
                ImagenUrl = producto.ImagenUrl
            };
        }

        model.Categorias = await db.Categorias
            .Where(c => c.Activo)
            .OrderBy(c => c.Nombre)
            .ToListAsync();

        return View(model);
    }

    // Guardar el producto y su fotografía.
    [HttpPost]
    [RequestSizeLimit(4 * 1024 * 1024)]
    public async Task<IActionResult> Editar(ProductoFormulario model)
    {
        var producto = model.IdProducto == 0
            ? new Producto()
            : await db.Productos.FindAsync(model.IdProducto);

        if (producto == null)
            return NotFound();

        bool categoriaValida = await db.Categorias
            .AnyAsync(c =>
                c.IdCategoria == model.IdCategoria && c.Activo);

        if (!categoriaValida)
        {
            ModelState.AddModelError(
                nameof(model.IdCategoria),
                "Selecciona una categoría activa.");
        }

        byte[]? contenidoImagen = null;
        string? extensionImagen = null;

        if (model.Imagen != null)
        {
            if (model.Imagen.Length == 0 ||
                model.Imagen.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError(
                    nameof(model.Imagen),
                    "La imagen debe pesar como máximo 2 MB y no estar vacía.");
            }
            else
            {
                using var memoria = new MemoryStream();
                await model.Imagen.CopyToAsync(memoria);

                contenidoImagen = memoria.ToArray();

                // Comprobar la firma del archivo.
                bool esJpg = contenidoImagen.Length >= 3 &&
                    contenidoImagen[0] == 0xFF &&
                    contenidoImagen[1] == 0xD8 &&
                    contenidoImagen[2] == 0xFF;

                byte[] firmaPng =
                    { 137, 80, 78, 71, 13, 10, 26, 10 };

                bool esPng = contenidoImagen.Length >= 8 &&
                    contenidoImagen.Take(8).SequenceEqual(firmaPng);

                if (esJpg)
                {
                    extensionImagen = ".jpg";
                }
                else if (esPng)
                {
                    extensionImagen = ".png";
                }
                else
                {
                    ModelState.AddModelError(
                        nameof(model.Imagen),
                        "Selecciona un archivo JPG o PNG.");
                }
            }
        }

        if (!ModelState.IsValid)
        {
            // Recuperar la imagen actual y las categorías.
            model.ImagenUrl = producto.ImagenUrl;

            model.Categorias = await db.Categorias
                .Where(c => c.Activo)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            return View(model);
        }

        string? archivoNuevo = null;

        if (contenidoImagen != null && extensionImagen != null)
        {
            string raizWeb = entorno.WebRootPath
                ?? Path.Combine(entorno.ContentRootPath, "wwwroot");

            string carpeta = Path.Combine(
                raizWeb, "images", "productos");

            Directory.CreateDirectory(carpeta);

            // Generar un nombre propio para evitar sobrescribir fotos.
            string nombreArchivo =
                Guid.NewGuid().ToString("N") + extensionImagen;

            archivoNuevo = Path.Combine(carpeta, nombreArchivo);

            await System.IO.File.WriteAllBytesAsync(
                archivoNuevo, contenidoImagen);

            producto.ImagenUrl =
                "/images/productos/" + nombreArchivo;
        }

        // Si no se sube una foto nueva, conservar la existente.
        producto.Nombre = model.Nombre.Trim();
        producto.Descripcion = model.Descripcion?.Trim();
        producto.Precio = model.Precio;
        producto.IdCategoria = model.IdCategoria;
        producto.Disponible = model.Disponible;

        if (model.IdProducto == 0)
            db.Productos.Add(producto);

        try
        {
            await db.SaveChangesAsync();
        }
        catch
        {
            // Evitar dejar una foto nueva si falla el guardado.
            if (archivoNuevo != null &&
                System.IO.File.Exists(archivoNuevo))
            {
                System.IO.File.Delete(archivoNuevo);
            }

            throw;
        }

        TempData["Mensaje"] = "Producto guardado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // Crear una categoría.
    [HttpPost]
    public async Task<IActionResult> Categoria(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre) ||
            nombre.Trim().Length > 80)
        {
            TempData["Error"] =
                "Ingresa una categoría de hasta 80 caracteres.";

            return RedirectToAction(nameof(Index));
        }

        nombre = nombre.Trim();

        var soloLetrasRegex = new Regex(@"^[\p{L}\s'\-]+$");
        if (!soloLetrasRegex.IsMatch(nombre))
        {
            TempData["Error"] =
                "El nombre de la categoría solo puede contener letras.";

            return RedirectToAction(nameof(Index));
        }

        if (await db.Categorias.AnyAsync(c => c.Nombre == nombre))
        {
            TempData["Error"] = "La categoría ya existe.";
            return RedirectToAction(nameof(Index));
        }

        db.Categorias.Add(new Categoria
        {
            Nombre = nombre,
            Activo = true
        });

        try
        {
            await db.SaveChangesAsync();
            TempData["Mensaje"] = "Categoría creada.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No se pudo crear la categoría. Comprueba si ya existe.";
        }

        return RedirectToAction(nameof(Index));
    }
}