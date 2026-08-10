using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourManagement.Domain.Entities;
namespace TourManagement.Infrastructure.Data.Configurations;
public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers"); builder.HasKey(x => x.Id); builder.Property(x => x.Email).HasMaxLength(256).IsRequired(); builder.HasIndex(x => x.Email).IsUnique(); builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired(); builder.Property(x => x.LastName).HasMaxLength(100).IsRequired(); builder.Property(x => x.Street).HasMaxLength(250); builder.Property(x => x.City).HasMaxLength(100); builder.Property(x => x.State).HasMaxLength(100);
    }
}
