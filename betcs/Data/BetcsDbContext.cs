using betcs.Models;
using Microsoft.EntityFrameworkCore;

namespace betcs.Data
{
    public class BetcsDbContext : DbContext
    {
        public BetcsDbContext(DbContextOptions<BetcsDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
    }
}