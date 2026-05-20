using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class CarEntityConfig : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> builder)
        {
            builder.ToTable("T_CARS");

            builder.HasKey(c => c.CarId);

            builder.Property(c => c.CarId)
                   .UseIdentityColumn();

            builder.Property(c => c.Make)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Model)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Year)
                   .IsRequired();

            builder.Property(c => c.ImageUrl)
                   .HasMaxLength(500);

            builder.Property(c => c.IsActive)
                   .HasDefaultValue(true);

            // FK: Car → Customer (configured on CustomerEntityConfig)
        }
    }
}
