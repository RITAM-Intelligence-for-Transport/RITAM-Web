using Microsoft.EntityFrameworkCore;
using RITAM.Domain.Entities;

namespace RITAM.Infrastructure.Persistence
{
    public class RitamDbContext(DbContextOptions<RitamDbContext> options) : DbContext(options)
    {
        public DbSet<Stop> Stops => Set<Stop>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("postgis");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RitamDbContext).Assembly);
        }
    }
}
