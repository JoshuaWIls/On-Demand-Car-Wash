namespace GreenCarWash.DTO
{
    public class ReviewRequestDto
    {
        public int BookingId { get; set; }
        public int ReviewerId { get; set; }
        public int RevieweeId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }

    public class ReviewResponseDto
    {
        public int ReviewId { get; set; }
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string? Message { get; set; }
    }
}
