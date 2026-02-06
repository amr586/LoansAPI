using Microsoft.EntityFrameworkCore;
using LoansAPI.Models;

namespace LoansAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Record> Records { get; set; }
    }
}
