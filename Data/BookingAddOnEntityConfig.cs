using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class BookingAddOnEntityConfig : IEntityTypeConfiguration<BookingAddOn>
    {
        public void Configure(EntityTypeBuilder<BookingAddOn> builder)
        {
            builder.ToTable("T_BOOKING_ADDONS");

            builder.HasKey(ba => ba.BookingAddOnId);

            builder.Property(ba => ba.BookingAddOnId)
                   .UseIdentityColumn();

            // FK: BookingAddOn → Booking
            builder.HasOne(ba => ba.Booking)
                   .WithMany(b => b.BookingAddOns)
                   .HasForeignKey(ba => ba.BookingId)
                   .OnDelete(DeleteBehavior.Cascade);

            // FK: BookingAddOn → AddOn
            builder.HasOne(ba => ba.AddOn)
                   .WithMany(a => a.BookingAddOns)
                   .HasForeignKey(ba => ba.AddOnId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
