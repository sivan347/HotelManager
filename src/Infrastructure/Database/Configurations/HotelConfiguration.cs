using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Database.Configurations;

internal sealed class HotelConfiguration : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.HasKey(t => t.Id);
        // add index for Latitude and Longitude to optimize geospatial queries
        builder.HasIndex(p => new { p.Latitude, p.Longitude })
            .HasDatabaseName("IX_Hotels_LatLong ");
    }
}
