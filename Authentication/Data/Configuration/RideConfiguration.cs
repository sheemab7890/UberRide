using Authentication.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace Authentication.Data.Configuration
{
    public class RideConfiguration : IEntityTypeConfiguration<Ride>
    {
        public void Configure(EntityTypeBuilder<Ride> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Fare)
                .HasPrecision(18, 2);

            builder.Property(x => x.RowVersion)
                .IsRowVersion();

            builder.HasOne(x => x.Rider)
                .WithMany()
                .HasForeignKey(x => x.RiderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Driver)
                .WithMany()
                .HasForeignKey(x => x.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.RideRequests)
                .WithOne(x => x.Ride)
                .HasForeignKey(x => x.RideId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.Status)
              .HasConversion<string>();

            builder.HasIndex(x => x.RiderId);

            builder.HasIndex(x => x.DriverId);

            builder.HasIndex(x => x.Status);

            builder.HasIndex(x => x.CreatedAt);
        }
    }
}
