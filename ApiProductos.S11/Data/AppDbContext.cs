using Microsoft.EntityFrameworkCore;
using ApiProductos.S11.Models;

namespace ApiProductos.S11.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor principal que usa la inyección de dependencias (para Program.cs)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Constructor vacío / de respaldo para que las herramientas de EF Core no fallen al crear la migración
        public AppDbContext()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ApiProductosDB;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        public DbSet<Producto> Productos { get; set; }
    }
}