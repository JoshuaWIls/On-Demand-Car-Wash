using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GreenCarWash.Data
{
    public class AddOnEntityConfig : IEntityTypeConfiguration<AddOn>
    {
        public void Configure(EntityTypeBuilder<AddOn> builder)
        {
            builder.ToTable("T_ADDONS");

            builder.HasKey(a => a.AddOnId);

            builder.Property(a => a.AddOnId)
                   .UseIdentityColumn();

            builder.Property(a => a.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(a => a.Price)
                   .IsRequired()
                   .HasColumnType("decimal(10,2)");

            builder.Property(a => a.IsActive)
                   .HasDefaultValue(true);
        }
    }
}
