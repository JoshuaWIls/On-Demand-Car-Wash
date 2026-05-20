namespace GreenCarWash.Models
{
    public class BookingAddOn
    {
        public int BookingAddOnId { get; set; }
        public int BookingId { get; set; }
        public int AddOnId { get; set; }

        // Navigation Properties
        public Booking Booking { get; set; } = null!;
        public AddOn AddOn { get; set; } = null!;
    }
}
