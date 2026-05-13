using Bilet17.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet17.DAL.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Agent> Agents { get; set; }
    }
}
