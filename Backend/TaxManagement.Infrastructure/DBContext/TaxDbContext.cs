using Microsoft.EntityFrameworkCore;
using TaxManagement.Entities.Models;

namespace TaxManagement.Infrastructure.DBContext
{
    public class TaxDbContext(DbContextOptions<TaxDbContext> options) : DbContext(options)
    {
        public DbSet<Tax> Taxes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tax>()
                .Property(t => t.TotalTaxAmount)
                .HasPrecision(18, 4);  

            base.OnModelCreating(modelBuilder);
        }

    }
}