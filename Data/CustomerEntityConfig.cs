using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class CustomerEntityConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("T_CUSTOMERS");

            builder.HasKey(c => c.CustomerId);

            builder.Property(c => c.CustomerId)
                   .UseIdentityColumn();

            builder.Property(c => c.FirstName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.LastName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Email)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.HasIndex(c => c.Email)
                   .IsUnique();

            builder.Property(c => c.Phone)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(c => c.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(c => c.IsActive)
                   .HasDefaultValue(true);

            // One Customer → Many Cars
            builder.HasMany(c => c.Cars)
                   .WithOne(car => car.Customer)
                   .HasForeignKey(car => car.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // One Customer → Many Bookings
            builder.HasMany(c => c.Bookings)
                   .WithOne(b => b.Customer)
                   .HasForeignKey(b => b.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
