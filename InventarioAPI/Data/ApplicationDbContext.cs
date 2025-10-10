namespace InventarioAPI.Data { 
using Microsoft.EntityFrameworkCore;
using InventarioAPI.Models;

    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Producto> Productos { get; set; }
    }

}