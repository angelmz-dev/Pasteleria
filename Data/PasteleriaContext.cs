using Microsoft.EntityFrameworkCore;
using Pasteleria.Models;

namespace Pasteleria.Data
{
    public class PasteleriaContext : DbContext
    {
        public PasteleriaContext(DbContextOptions<PasteleriaContext> options) : base(options)
        {
        }

        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Postres> Postres { get; set; }
        public DbSet<Ventas> Ventas { get; set; }
        public DbSet<Detalles> DetallesVentas { get; set; }
        public DbSet<Pedido> Pedidos => Set<Pedido>();
        public DbSet<DetallePedido> DetallesPedidos => Set<DetallePedido>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Postres>(entity =>
            {
                entity.Property(p => p.EsPersonalizable)
                    .HasDefaultValue(false)
                    .ValueGeneratedNever();

                entity.Property(p => p.Activo)
                    .HasDefaultValue(true)
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(p => p.IdPedido);

                entity.Property(p => p.NombreCliente)
                    .IsRequired()
                    .HasMaxLength(120);

                entity.Property(p => p.TelefonoCliente)
                    .HasMaxLength(30);

                entity.Property(p => p.CanalOrigen)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(p => p.Estado)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(p => p.Notas)
                    .HasMaxLength(500);

                entity.Property(p => p.Total)
                    .HasPrecision(18, 2);

                entity.Property(p => p.Anticipo)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0m)
                    .ValueGeneratedNever();

                entity.HasOne(p => p.Usuario)
                    .WithMany()
                    .HasForeignKey(p => p.IdUsuario)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(p => p.FechaEntrega);
                entity.HasIndex(p => p.Estado);
            });

            modelBuilder.Entity<DetallePedido>(entity =>
            {
                entity.HasKey(d => d.IdDetallePedido);

                entity.Property(d => d.PrecioUnitario)
                    .HasPrecision(18, 2);

                entity.Property(d => d.NotasPersonalizacion)
                    .HasMaxLength(300);

                entity.HasOne(d => d.Pedido)
                    .WithMany(p => p.Detalles)
                    .HasForeignKey(d => d.IdPedido)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Postre)
                    .WithMany()
                    .HasForeignKey(d => d.IdPostre)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
