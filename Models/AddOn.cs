namespace GreenCarWash.Models
{
    public class AddOn
    {
        public int AddOnId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<BookingAddOn> BookingAddOns { get; set; } = new List<BookingAddOn>();
    }
}
