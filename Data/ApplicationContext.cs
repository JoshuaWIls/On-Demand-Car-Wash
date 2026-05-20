using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options) { }
        public DbSet<Customer>       T_CUSTOMERS        { get; set; }
        public DbSet<Washer>         T_WASHERS          { get; set; }
        public DbSet<Car>            T_CARS             { get; set; }
        public DbSet<ServicePackage> T_SERVICE_PACKAGES { get; set; }
        public DbSet<AddOn>          T_ADDONS           { get; set; }
        public DbSet<Booking>        T_BOOKINGS         { get; set; }
        public DbSet<BookingAddOn>   T_BOOKING_ADDONS   { get; set; }
        public DbSet<Review>         T_REVIEWS          { get; set; }
        public DbSet<PromoCode>      T_PROMO_CODES      { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new CustomerEntityConfig());
            modelBuilder.ApplyConfiguration(new WasherEntityConfig());
            modelBuilder.ApplyConfiguration(new CarEntityConfig());
            modelBuilder.ApplyConfiguration(new ServicePackageEntityConfig());
            modelBuilder.ApplyConfiguration(new AddOnEntityConfig());
            modelBuilder.ApplyConfiguration(new BookingEntityConfig());
            modelBuilder.ApplyConfiguration(new BookingAddOnEntityConfig());
            modelBuilder.ApplyConfiguration(new ReviewEntityConfig());

            modelBuilder.Entity<PromoCode>(e =>
            {
                e.ToTable("T_PROMO_CODES");
                e.HasKey(p => p.PromoCodeId);
                e.Property(p => p.Code).IsRequired().HasMaxLength(50);
                e.Property(p => p.DiscountPercent).HasColumnType("decimal(5,2)");
            });
        }
    }
}