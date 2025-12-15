using After.Models;
using Microsoft.EntityFrameworkCore;

namespace After.Services
{
    public class AppDbContext : DbContext
    {
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<BookCategory> BookCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
                .Entity<BookCategory>()
                .Property(e => e.DueDateCalculation)
                .HasConversion(
                    e => e.Value,
                    v => DueDateCalculation.FromValue(v)
                );
        }
    }
}