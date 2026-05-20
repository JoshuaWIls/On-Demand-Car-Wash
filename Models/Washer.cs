namespace GreenCarWash.Models
{
    public class Washer
    {
        public int     WasherId          { get; set; }
        public string  Name              { get; set; } = string.Empty;
        public string  Email             { get; set; } = string.Empty;
        public string  Phone             { get; set; } = string.Empty;
        public string  PasswordHash      { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public decimal AverageRating     { get; set; } = 0;
        public bool    IsActive          { get; set; } = true;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}