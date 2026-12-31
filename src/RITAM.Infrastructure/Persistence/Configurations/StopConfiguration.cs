using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RITAM.Domain.Entities;

namespace RITAM.Infrastructure.Persistence.Configurations
{
    public class StopConfiguration : IEntityTypeConfiguration<Stop>
    {
        public void Configure(EntityTypeBuilder<Stop> builder)
        {
            builder.Property(stop => stop.Name).HasMaxLength(200);

            // geography (rather than geometry) makes PostGIS measure distances in metres.
            builder.Property(stop => stop.Location).HasColumnType("geography (Point, 4326)");
        }
    }
}
