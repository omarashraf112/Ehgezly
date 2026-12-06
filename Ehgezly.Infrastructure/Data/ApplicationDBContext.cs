using Ehgezly.Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ehgezly.Infrastructure.Data
{
    public class ApplicationDBContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<Court> Courts { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Money
            builder.Entity<Court>().Property(c => c.PricePerHour).HasPrecision(10, 2);
            builder.Entity<Court>().Property(c => c.PeakPricePerHour).HasPrecision(10, 2);
            builder.Entity<Booking>().Property(b => b.TotalPrice).HasPrecision(10, 2);
            builder.Entity<Payment>().Property(p => p.Amount).HasPrecision(10, 2);

            // Coordinates
            builder.Entity<Branch>().Property(b => b.Latitude).HasPrecision(9, 6);
            builder.Entity<Branch>().Property(b => b.Longitude).HasPrecision(9, 6);

            // Overlap check index
            builder.Entity<Booking>()
                .HasIndex(b => new { b.CourtId, b.StartTime, b.EndTime });

            // Relations back to ApplicationUser: Restrict to avoid multiple cascade paths
            builder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithMany()
                .HasForeignKey(b => b.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.Client)
                .WithMany()
                .HasForeignKey(b => b.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment -> Booking (one-to-one)
            builder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}