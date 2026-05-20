using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class WasherEntityConfig : IEntityTypeConfiguration<Washer>
    {
        public void Configure(EntityTypeBuilder<Washer> builder)
        {
            builder.ToTable("T_WASHERS");

            builder.HasKey(w => w.WasherId);

            builder.Property(w => w.WasherId)
                   .UseIdentityColumn();

            builder.Property(w => w.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(w => w.Email)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.HasIndex(w => w.Email)
                   .IsUnique();

            builder.Property(w => w.Phone)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(w => w.PasswordHash)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(w => w.AverageRating)
                   .HasColumnType("decimal(3,2)")
                   .HasDefaultValue(0.00m);

            builder.Property(w => w.IsActive)
                   .HasDefaultValue(true);

            // One Washer → Many Bookings
            builder.HasMany(w => w.Bookings)
                   .WithOne(b => b.Washer)
                   .HasForeignKey(b => b.WasherId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
