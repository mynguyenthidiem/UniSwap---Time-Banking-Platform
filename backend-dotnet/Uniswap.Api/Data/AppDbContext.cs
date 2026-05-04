using Microsoft.EntityFrameworkCore;
using Uniswap.Api.Models;

namespace Uniswap.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Report> Reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users table
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasDefaultValue("client");
            e.Property(u => u.Rating).HasDefaultValue(0.00m);
            e.Property(u => u.TotalReviews).HasDefaultValue(0);
            e.Property(u => u.CreditsEarned).HasDefaultValue(5.00m);
            e.Property(u => u.CreditsSpent).HasDefaultValue(0.00m);
            e.Property(u => u.IsVerified).HasDefaultValue(false);
            e.Property(u => u.PasswordHash)
             .HasDefaultValue("$2b$10$vI8aWBnW3fID.ZQ4/zo1G.q1lRps.9cGLcZEiGDMVr5yUP1KUOYTa");
            e.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");

            // Self-referencing navigation via Bookings
            e.HasMany(u => u.ProvidedBookings)
             .WithOne(b => b.Provider)
             .HasForeignKey(b => b.ProviderId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(u => u.RequestedBookings)
             .WithOne(b => b.Requester)
             .HasForeignKey(b => b.RequesterId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(u => u.ReviewsGiven)
             .WithOne(r => r.Reviewer)
             .HasForeignKey(r => r.ReviewerId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(u => u.ReviewsReceived)
             .WithOne(r => r.ReviewedUser)
             .HasForeignKey(r => r.ReviewedUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(u => u.ReportsFiled)
             .WithOne(r => r.Reporter)
             .HasForeignKey(r => r.ReporterId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(u => u.ReportsAgainst)
             .WithOne(r => r.ReportedUser)
             .HasForeignKey(r => r.ReportedUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Services table
        modelBuilder.Entity<Service>(e =>
        {
            e.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");
            e.HasOne(s => s.User)
             .WithMany(u => u.Services)
             .HasForeignKey(s => s.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Bookings table
        modelBuilder.Entity<Booking>(e =>
        {
            e.Property(b => b.Status).HasDefaultValue("pending");
            e.Property(b => b.CreditsSettled).HasDefaultValue(false);
            e.Property(b => b.CreatedAt).HasDefaultValueSql("GETDATE()");

            e.HasOne(b => b.Service)
             .WithMany(s => s.Bookings)
             .HasForeignKey(b => b.ServiceId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Reviews table
        modelBuilder.Entity<Review>(e =>
        {
            e.Property(r => r.CreatedAt).HasDefaultValueSql("GETDATE()");
            e.HasOne(r => r.Booking)
             .WithMany(b => b.Reviews)
             .HasForeignKey(r => r.BookingId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Reports table
        modelBuilder.Entity<Report>(e =>
        {
            e.Property(r => r.Status).HasDefaultValue("pending");
            e.Property(r => r.CreatedAt).HasDefaultValueSql("GETDATE()");
            e.HasOne(r => r.Booking)
             .WithMany(b => b.Reports)
             .HasForeignKey(r => r.BookingId)
             .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
