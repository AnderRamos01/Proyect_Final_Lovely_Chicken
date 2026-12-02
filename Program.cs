using ProyectoDiseño.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Configurar la conexión con SQL Server.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "No se encontró la conexión DefaultConnection.")));

// Agregar controladores y vistas.
builder.Services.AddControllersWithViews();

// Configurar formatos numéricos y fechas.
builder.Services.Configure<Microsoft.AspNetCore.Builder.RequestLocalizationOptions>(
    options =>
    {
        var cultura = new System.Globalization.CultureInfo("es-PE");

        options.DefaultRequestCulture =
            new Microsoft.AspNetCore.Localization.RequestCulture(cultura);

        options.SupportedCultures = new[] { cultura };
        options.SupportedUICultures = new[] { cultura };
        options.RequestCultureProviders.Clear();
    });


// Configurar las opciones de la tienda.
builder.Services.AddOptions<ProyectoDiseño.Services.TiendaOptions>()
    .Bind(builder.Configuration.GetSection("Tienda"))
    .Validate(
        o => o.TarifaDelivery >= 0 && o.TarifaDelivery <= 9999,
        "Revisa la tarifa de delivery.")
    .ValidateOnStart();

// Registrar el servicio del carrito.
builder.Services.AddScoped<ProyectoDiseño.Services.CarritoService>();

builder.Services.AddDistributedMemoryCache();


// Configurar la sesión del carrito.
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Configurar la autenticación por cookies.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/AccesoDenegado";

        options.Cookie.Name = "LovelyChicken.Sesion";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

// Configurar la autorización.
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRequestLocalization();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();