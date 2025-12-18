using CaprarSalajan_AnaCezaraLab4.Models;
using Microsoft.EntityFrameworkCore;

namespace CaprarSalajan_AnaCezaraLab4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
