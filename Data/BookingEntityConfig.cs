using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class BookingEntityConfig : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("T_BOOKINGS");

            builder.HasKey(b => b.BookingId);

            builder.Property(b => b.BookingId)
                   .UseIdentityColumn();

            builder.Property(b => b.Status)
                   .HasConversion<string>()
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(b => b.TotalPrice)
                   .HasColumnType("decimal(10,2)")
                   .IsRequired();

            builder.Property(b => b.Location)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(b => b.Notes)
                   .HasMaxLength(500);

            builder.Property(b => b.CreatedDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            // FK: Booking → Customer
            builder.HasOne(b => b.Customer)
                   .WithMany(c => c.Bookings)
                   .HasForeignKey(b => b.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // FK: Booking → Washer (nullable)
            builder.HasOne(b => b.Washer)
                   .WithMany(w => w.Bookings)
                   .HasForeignKey(b => b.WasherId)
                   .OnDelete(DeleteBehavior.SetNull);

            // FK: Booking → Car
            builder.HasOne(b => b.Car)
                   .WithMany(c => c.Bookings)
                   .HasForeignKey(b => b.CarId)
                   .OnDelete(DeleteBehavior.Restrict);

            // FK: Booking → ServicePackage
            builder.HasOne(b => b.Package)
                   .WithMany(p => p.Bookings)
                   .HasForeignKey(b => b.PackageId)
                   .OnDelete(DeleteBehavior.Restrict);

            // One Booking → One Review
            builder.HasOne(b => b.Review)
                   .WithOne(r => r.Booking)
                   .HasForeignKey<Review>(r => r.BookingId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
