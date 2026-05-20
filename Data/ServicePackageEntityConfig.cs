using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class ServicePackageEntityConfig : IEntityTypeConfiguration<ServicePackage>
    {
        public void Configure(EntityTypeBuilder<ServicePackage> builder)
        {
            builder.ToTable("T_SERVICE_PACKAGES");

            builder.HasKey(p => p.PackageId);

            builder.Property(p => p.PackageId)
                   .UseIdentityColumn();

            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Description)
                   .HasMaxLength(500);

            builder.Property(p => p.Price)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            builder.Property(p => p.IsActive)
                   .HasDefaultValue(true);
        }
    }
}
