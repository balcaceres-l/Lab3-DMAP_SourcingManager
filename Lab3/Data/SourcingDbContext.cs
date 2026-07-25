using Microsoft.EntityFrameworkCore;

using Lab3.Models;
namespace Lab3.Data
{
    public class SourcingDbContext : DbContext

    {
        public SourcingDbContext(DbContextOptions<SourcingDbContext> options) : base(options) { }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<CategoriaProveedor> CategoriaProveedores
        {
            get; set;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoriaProveedor>().HasData(

                new CategoriaProveedor { Id = 1, name = "Electrónica" },
                new CategoriaProveedor { Id = 2, name = "Ropa" },
                new CategoriaProveedor { Id = 3, name = "Alimentos" }
            );
        }
    }
}
