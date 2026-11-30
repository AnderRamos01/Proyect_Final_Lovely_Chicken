using Microsoft.EntityFrameworkCore;
using ProyectoDiseño.Models;

namespace ProyectoDiseño.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Insumo> Insumos { get; set; }
        public DbSet<ProductoInsumo> ProductosInsumos { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }
        public DbSet<Caja> Cajas { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<MovimientoCaja> MovimientosCaja { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ROL - USUARIO
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            // CATEGORIA - PRODUCTO
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            // PRODUCTO - PRODUCTOINSUMO
            modelBuilder.Entity<ProductoInsumo>()
                .HasOne(pi => pi.Producto)
                .WithMany(p => p.ProductosInsumos)
                .HasForeignKey(pi => pi.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            // INSUMO - PRODUCTOINSUMO
            modelBuilder.Entity<ProductoInsumo>()
                .HasOne(pi => pi.Insumo)
                .WithMany(i => i.ProductosInsumos)
                .HasForeignKey(pi => pi.IdInsumo)
                .OnDelete(DeleteBehavior.Restrict);

            // USUARIO - PEDIDO (PERSONAL QUE REGISTRA)
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.UsuarioRegistro)
                .WithMany(u => u.PedidosRegistrados)
                .HasForeignKey(p => p.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.Restrict);

            // USUARIO - PEDIDO (CLIENTE)
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.UsuarioCliente)
                .WithMany(u => u.PedidosCliente)
                .HasForeignKey(p => p.IdUsuarioCliente)
                .OnDelete(DeleteBehavior.Restrict);

            // MESA - PEDIDO
            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Mesa)
                .WithMany(m => m.Pedidos)
                .HasForeignKey(p => p.IdMesa)
                .OnDelete(DeleteBehavior.Restrict);

            // PEDIDO - DETALLEPEDIDO
            modelBuilder.Entity<DetallePedido>()
                .HasOne(d => d.Pedido)
                .WithMany(p => p.DetallesPedido)
                .HasForeignKey(d => d.IdPedido)
                .OnDelete(DeleteBehavior.Restrict);

            // PRODUCTO - DETALLEPEDIDO
            modelBuilder.Entity<DetallePedido>()
                .HasOne(d => d.Producto)
                .WithMany(p => p.DetallesPedido)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            // USUARIO - CAJA (APERTURA)
            modelBuilder.Entity<Caja>()
                .HasOne(c => c.UsuarioApertura)
                .WithMany(u => u.CajasAbiertas)
                .HasForeignKey(c => c.IdUsuarioApertura)
                .OnDelete(DeleteBehavior.Restrict);

            // USUARIO - CAJA (CIERRE)
            modelBuilder.Entity<Caja>()
                .HasOne(c => c.UsuarioCierre)
                .WithMany(u => u.CajasCerradas)
                .HasForeignKey(c => c.IdUsuarioCierre)
                .OnDelete(DeleteBehavior.Restrict);

            // PEDIDO - VENTA (UN PEDIDO PUEDE TENER UNA VENTA)
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Pedido)
                .WithOne(p => p.Venta)
                .HasForeignKey<Venta>(v => v.IdPedido)
                .OnDelete(DeleteBehavior.Restrict);

            // USUARIO - VENTA (CAJERO)
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cajero)
                .WithMany(u => u.Ventas)
                .HasForeignKey(v => v.IdCajero)
                .OnDelete(DeleteBehavior.Restrict);

            // CAJA - VENTA
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Caja)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.IdCaja)
                .OnDelete(DeleteBehavior.Restrict);

            // CAJA - MOVIMIENTOCAJA
            modelBuilder.Entity<MovimientoCaja>()
                .HasOne(m => m.Caja)
                .WithMany(c => c.MovimientosCaja)
                .HasForeignKey(m => m.IdCaja)
                .OnDelete(DeleteBehavior.Restrict);

            // USUARIO - MOVIMIENTOCAJA
            modelBuilder.Entity<MovimientoCaja>()
                .HasOne(m => m.Usuario)
                .WithMany(u => u.MovimientosCaja)
                .HasForeignKey(m => m.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            // VALORES UNICOS
            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.NomRol)
                .IsUnique();

            modelBuilder.Entity<Categoria>()
                .HasIndex(c => c.Nombre)
                .IsUnique();

            modelBuilder.Entity<Mesa>()
                .HasIndex(m => m.Numero)
                .IsUnique();

            // Permite varios usuarios sin correo,
            // pero impide repetir los correos registrados.
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique()
                .HasFilter("[Correo] IS NOT NULL");

            // Evita repetir el mismo insumo en un producto.
            modelBuilder.Entity<ProductoInsumo>()
                .HasIndex(pi => new { pi.IdProducto, pi.IdInsumo })
                .IsUnique();

            modelBuilder.Entity<Pedido>().HasIndex(p => p.TokenConfirmacion)
                .IsUnique().HasFilter("[TokenConfirmacion] IS NOT NULL");

            // DATOS PREDETERMINADOS
            modelBuilder.Entity<Rol>().HasData(
                new Rol { IdRol = 1, NomRol = "Administrador" },
                new Rol { IdRol = 2, NomRol = "Cajero" },
                new Rol { IdRol = 3, NomRol = "Mozo" },
                new Rol { IdRol = 4, NomRol = "Cocina" },
                new Rol { IdRol = 5, NomRol = "Cliente" }
            );
        }
    }
}