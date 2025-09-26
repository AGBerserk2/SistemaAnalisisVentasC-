using Microsoft.EntityFrameworkCore;
using Persistance.Entity;
using Persistence.Entities;

namespace Persistence.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<order_details> OrderDetails { get; set; }
        public DbSet<DataSource> DataSources { get; set; }
        public DbSet<Category> Category { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=BERSERK;Database=SisAnalisisVentas;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
