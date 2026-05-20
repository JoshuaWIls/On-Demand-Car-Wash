namespace GreenCarWash.DTO
{
    public class CarRequestDto
    {
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CarResponseDto
    {
        public int CarId { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? ImageUrl { get; set; }
    }
}
