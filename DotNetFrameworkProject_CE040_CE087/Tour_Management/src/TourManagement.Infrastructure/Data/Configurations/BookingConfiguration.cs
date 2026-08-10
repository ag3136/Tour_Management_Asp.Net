using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourManagement.Domain.Entities;
namespace TourManagement.Infrastructure.Data.Configurations;
public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings"); builder.HasKey(x => x.Id); builder.Property(x => x.TourName).HasMaxLength(150).IsRequired(); builder.Property(x => x.Place).HasMaxLength(150).IsRequired(); builder.Property(x => x.Email).HasMaxLength(256).IsRequired(); builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired(); builder.HasOne(x => x.TourPackage).WithMany(x => x.Bookings).HasForeignKey(x => x.TourPackageId).OnDelete(DeleteBehavior.Restrict); builder.HasOne(x => x.Customer).WithMany(x => x.Bookings).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.SetNull);
    }
}
