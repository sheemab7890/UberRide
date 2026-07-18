using Authentication.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Authentication.Data.Configuration
{
    public class RideRequestConfiguration : IEntityTypeConfiguration<RideRequest>
    {
        public void Configure(EntityTypeBuilder<RideRequest> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Driver)
                .WithMany()
                .HasForeignKey(x => x.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Ride)
                .WithMany(x => x.RideRequests)
                .HasForeignKey(x => x.RideId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.Status)
            .HasConversion<string>();

            builder.HasIndex(x => x.DriverId);

            builder.HasIndex(x => x.RideId);

            builder.HasIndex(x => x.Status);

            // One request per driver per ride
            builder.HasIndex(x => new
            {
                x.RideId,
                x.DriverId
            }).IsUnique();
        }
    }
}
