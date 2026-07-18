using Microsoft.EntityFrameworkCore;
using Authentication.Entity;

namespace Authentication.Data
{

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<Driver> Drivers => Set<Driver>();
        public DbSet<Ride> Rides => Set<Ride>();
        public DbSet<RideRequest> RideRequests => Set<RideRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User -> UserRoles (One to Many)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Roles)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Email must be unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Store enum as enum type
            modelBuilder.Entity<UserRole>()
                .Property(r => r.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Driver>()
                .Property(s => s.Status)
                .HasConversion<string>();

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }
    }
}
