
using lab1.Model;
using Microsoft.EntityFrameworkCore;

namespace lab1.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // User table
        public DbSet<User> Users { get; set; }

        // Support ticket table
        public DbSet<Ticket> Tickets { get; set; }
    }
}
