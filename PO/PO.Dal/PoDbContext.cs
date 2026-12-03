using Microsoft.EntityFrameworkCore;
using PO.Entities;

namespace PO.DAL
{
    public class PoDbContext : DbContext
    {
        public PoDbContext()
        {
        }

        public PoDbContext(DbContextOptions<PoDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=AMRUTHA96535W2\\SQLEXPRESS;Database=EFCoreDb;Integrated Security=True;TrustServerCertificate=True");
            }
        }
    }
}