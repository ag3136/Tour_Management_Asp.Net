using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourManagement.Domain.Entities;
namespace TourManagement.Infrastructure.Data.Configurations;
public sealed class TourPackageConfiguration : IEntityTypeConfiguration<TourPackage>
{
    public void Configure(EntityTypeBuilder<TourPackage> builder)
    {
        builder.ToTable("TourPackages"); builder.HasKey(x => x.Id); builder.Property(x => x.Name).HasMaxLength(150).IsRequired(); builder.Property(x => x.Place).HasMaxLength(150).IsRequired(); builder.Property(x => x.Price).HasPrecision(18, 2); builder.Property(x => x.Locations).HasMaxLength(1000); builder.Property(x => x.Description).HasMaxLength(4000); builder.Property(x => x.ImageFileName).HasMaxLength(255);
    }
}
