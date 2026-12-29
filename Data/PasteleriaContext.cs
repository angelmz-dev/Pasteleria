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
        }
    }
}
