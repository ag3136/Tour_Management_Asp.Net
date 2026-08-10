using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tour_Management.Domain.Entities;

namespace Tour_Management.Infrastructure.Data;

/// <summary>
/// EF Core 8 PostgreSQL database context replacing the legacy Web Forms ADO.NET data access.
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

        builder.HasDefaultSchema("public");
        builder.HasPostgresExtension("uuid-ossp");

        builder.Entity<Tour>(entity =>
        {
            entity.ToTable("tours", "public");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(t => t.Name).HasColumnName("name").HasColumnType("character varying(150)").HasMaxLength(150).IsRequired();
            entity.Property(t => t.Place).HasColumnName("place").HasColumnType("character varying(120)").HasMaxLength(120).IsRequired();
            entity.Property(t => t.Days).HasColumnName("days").HasColumnType("integer");
            entity.Property(t => t.Price).HasColumnName("price").HasColumnType("numeric(18,2)").HasPrecision(18, 2);
            entity.Property(t => t.Locations).HasColumnName("locations").HasColumnType("character varying(500)").HasMaxLength(500);
            entity.Property(t => t.Description).HasColumnName("description").HasColumnType("text").HasMaxLength(4000);
            entity.Property(t => t.ImageFileName).HasColumnName("image_file_name").HasColumnType("character varying(260)").HasMaxLength(260);
            entity.Property(t => t.CreatedDate).HasColumnName("created_date").HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(t => t.ModifiedDate).HasColumnName("modified_date").HasColumnType("timestamp with time zone");
            entity.Property(t => t.IsActive).HasColumnName("is_active").HasColumnType("boolean").HasDefaultValue(true);
            entity.Property(t => t.CreatedBy).HasColumnName("created_by").HasColumnType("character varying(256)").HasMaxLength(256).IsRequired();
            entity.Property(t => t.ModifiedBy).HasColumnName("modified_by").HasColumnType("character varying(256)").HasMaxLength(256);
            entity.HasIndex(t => t.Name).HasDatabaseName("ix_tours_name");
        });

        builder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers", "public");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(c => c.Email).HasColumnName("email").HasColumnType("character varying(256)").HasMaxLength(256).IsRequired();
            entity.Property(c => c.FirstName).HasColumnName("first_name").HasColumnType("character varying(100)").HasMaxLength(100).IsRequired();
            entity.Property(c => c.LastName).HasColumnName("last_name").HasColumnType("character varying(100)").HasMaxLength(100).IsRequired();
            entity.Property(c => c.Gender).HasColumnName("gender").HasColumnType("character varying(30)").HasMaxLength(30);
            entity.Property(c => c.DateOfBirth).HasColumnName("date_of_birth").HasColumnType("timestamp with time zone");
            entity.Property(c => c.Street).HasColumnName("street").HasColumnType("character varying(250)").HasMaxLength(250);
            entity.Property(c => c.City).HasColumnName("city").HasColumnType("character varying(100)").HasMaxLength(100);
            entity.Property(c => c.State).HasColumnName("state").HasColumnType("character varying(100)").HasMaxLength(100);
            entity.Property(c => c.CreatedDate).HasColumnName("created_date").HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(c => c.ModifiedDate).HasColumnName("modified_date").HasColumnType("timestamp with time zone");
            entity.Property(c => c.IsActive).HasColumnName("is_active").HasColumnType("boolean").HasDefaultValue(true);
            entity.Property(c => c.CreatedBy).HasColumnName("created_by").HasColumnType("character varying(256)").HasMaxLength(256).IsRequired();
            entity.Property(c => c.ModifiedBy).HasColumnName("modified_by").HasColumnType("character varying(256)").HasMaxLength(256);
            entity.HasIndex(c => c.Email).IsUnique().HasDatabaseName("ux_customers_email");
        });

        builder.Entity<Booking>(entity =>
        {
            entity.ToTable("bookings", "public");
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(b => b.TourId).HasColumnName("tour_id").HasColumnType("integer");
            entity.Property(b => b.CustomerId).HasColumnName("customer_id").HasColumnType("integer");
            entity.Property(b => b.TourName).HasColumnName("tour_name").HasColumnType("character varying(150)").HasMaxLength(150).IsRequired();
            entity.Property(b => b.Place).HasColumnName("place").HasColumnType("character varying(120)").HasMaxLength(120).IsRequired();
            entity.Property(b => b.Email).HasColumnName("email").HasColumnType("character varying(256)").HasMaxLength(256).IsRequired();
            entity.Property(b => b.FirstName).HasColumnName("first_name").HasColumnType("character varying(100)").HasMaxLength(100).IsRequired();
            entity.Property(b => b.BookingDate).HasColumnName("booking_date").HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(b => b.CreatedDate).HasColumnName("created_date").HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(b => b.ModifiedDate).HasColumnName("modified_date").HasColumnType("timestamp with time zone");
            entity.Property(b => b.IsActive).HasColumnName("is_active").HasColumnType("boolean").HasDefaultValue(true);
            entity.Property(b => b.CreatedBy).HasColumnName("created_by").HasColumnType("character varying(256)").HasMaxLength(256).IsRequired();
            entity.Property(b => b.ModifiedBy).HasColumnName("modified_by").HasColumnType("character varying(256)").HasMaxLength(256);
            entity.HasOne(b => b.Tour).WithMany(t => t.Bookings).HasForeignKey(b => b.TourId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(b => b.Customer).WithMany(c => c.Bookings).HasForeignKey(b => b.CustomerId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(b => b.Email).HasDatabaseName("ix_bookings_email");
        });
    }
}
