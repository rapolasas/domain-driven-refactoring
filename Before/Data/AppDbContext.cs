using Before.Models;
using Microsoft.EntityFrameworkCore;

namespace Before.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<BookCategory> BookCategories { get; set; }
    }
}