namespace GreenCarWash.Models
{
    public enum BookingStatus
    {
        Pending,
        Accepted,
        Declined,
        InProgress,
        Completed,
        Cancelled
    }

    public class Booking
    {
        public int BookingId { get; set; }
        public int CustomerId { get; set; }
        public int? WasherId { get; set; }
        public int CarId { get; set; }
        public int PackageId { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public decimal TotalPrice { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public Customer Customer { get; set; } = null!;
        public Washer? Washer { get; set; }
        public Car Car { get; set; } = null!;
        public ServicePackage Package { get; set; } = null!;
        public ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();
        public Review? Review { get; set; }
    }
}
