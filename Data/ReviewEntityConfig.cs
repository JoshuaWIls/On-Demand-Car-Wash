using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class ReviewEntityConfig : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("T_REVIEWS");

            builder.HasKey(r => r.ReviewId);

            builder.Property(r => r.ReviewId)
                   .UseIdentityColumn();

            builder.Property(r => r.ReviewerId)
                   .IsRequired();

            builder.Property(r => r.RevieweeId)
                   .IsRequired();

            builder.Property(r => r.Rating)
                   .IsRequired();

            builder.Property(r => r.Comment)
                   .HasMaxLength(500);

            builder.Property(r => r.CreatedDate)
                   .IsRequired()
                   .HasDefaultValueSql("GETUTCDATE()");

            // FK configured in BookingEntityConfig (HasOne Review)
        }
    }
}
