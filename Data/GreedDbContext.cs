using Microsoft.EntityFrameworkCore;
using GreedIslandApp.Models;

namespace GreedIslandApp.Data
{
    public class GreedDbContext : DbContext
    {
        public GreedDbContext(DbContextOptions<GreedDbContext> options)
            : base(options)
        {
        }

        public DbSet<Card> Cards { get; set; }
    }
}
