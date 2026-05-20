namespace GreenCarWash.DTO
{
    public class BookingRequestDto
    {
        public int      CustomerId { get; set; }
        public int      CarId      { get; set; }
        public int      PackageId  { get; set; }
        public List<int> AddOnIds  { get; set; } = new();
        public string   Location   { get; set; } = string.Empty;
        public string?  Notes      { get; set; }
        public string?  PromoCode  { get; set; }
    }

    public class ScheduleBookingRequestDto : BookingRequestDto
    {
        public DateTime ScheduledDate { get; set; }
    }

    public class BookingResponseDto
    {
        public int       BookingId     { get; set; }
        public string    Status        { get; set; } = string.Empty;
        public decimal   OriginalPrice { get; set; }
        public decimal   Discount      { get; set; }
        public decimal   TotalPrice    { get; set; }
        public string?   PromoCode     { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string?   WasherName    { get; set; }
        public string?   Message       { get; set; }
    }
}