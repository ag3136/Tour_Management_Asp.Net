using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tour_Management.Domain.Entities;

namespace Tour_Management.Infrastructure.Data;

/// <summary>
/// EF Core 8 database context replacing the legacy Web Forms ADO.NET data access.
/// </summary>
public sealed class TourManagementDbContext : IdentityDbContext
{
    public TourManagementDbContext(DbContextOptions<TourManagementDbContext> options) : base(options)
    {
    }

    public DbSet<Tour> Tours => Set<Tour>();

    public DbSet<Booking> Bookings => Set<Booking>();

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Tour>(entity =>
        {
            entity.ToTable("Tours");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).HasMaxLength(150).IsRequired();
            entity.Property(t => t.Place).HasMaxLength(120).IsRequired();
            entity.Property(t => t.Price).HasPrecision(18, 2);
            entity.Property(t => t.Locations).HasMaxLength(500);
            entity.Property(t => t.Description).HasMaxLength(4000);
            entity.Property(t => t.ImageFileName).HasMaxLength(260);
            entity.Property(t => t.CreatedBy).HasMaxLength(256).IsRequired();
            entity.Property(t => t.ModifiedBy).HasMaxLength(256);
            entity.HasIndex(t => t.Name);
        });

        builder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Email).HasMaxLength(256).IsRequired();
            entity.Property(c => c.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(c => c.LastName).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Gender).HasMaxLength(30);
            entity.Property(c => c.Street).HasMaxLength(250);
            entity.Property(c => c.City).HasMaxLength(100);
            entity.Property(c => c.State).HasMaxLength(100);
            entity.Property(c => c.CreatedBy).HasMaxLength(256).IsRequired();
            entity.Property(c => c.ModifiedBy).HasMaxLength(256);
            entity.HasIndex(c => c.Email).IsUnique();
        });

        builder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.TourName).HasMaxLength(150).IsRequired();
            entity.Property(b => b.Place).HasMaxLength(120).IsRequired();
            entity.Property(b => b.Email).HasMaxLength(256).IsRequired();
            entity.Property(b => b.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(b => b.CreatedBy).HasMaxLength(256).IsRequired();
            entity.Property(b => b.ModifiedBy).HasMaxLength(256);
            entity.HasOne(b => b.Tour).WithMany(t => t.Bookings).HasForeignKey(b => b.TourId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(b => b.Customer).WithMany(c => c.Bookings).HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(b => b.Email);
        });
    }
}
