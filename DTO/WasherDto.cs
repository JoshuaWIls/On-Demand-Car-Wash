namespace GreenCarWash.DTO
{
    public class WasherLoginRequestDto
    {
        public string Email    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class WasherRespondDto
    {
        public string Action { get; set; } = string.Empty;
    }

    public class WasherCompleteDto
    {
        public string? PhotoUrl { get; set; }
    }

    public class WasherProfileResponseDto
    {
        public int     WasherId          { get; set; }
        public string  Name              { get; set; } = string.Empty;
        public string  Email             { get; set; } = string.Empty;
        public string  Phone             { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public decimal AverageRating     { get; set; }
        public bool    IsActive          { get; set; }
    }

    public class WasherUpdateProfileDto
    {
        public string  Name              { get; set; } = string.Empty;
        public string  Phone             { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
    }

    public class WasherCreateDto
    {
        public string Name     { get; set; } = string.Empty;
        public string Email    { get; set; } = string.Empty;
        public string Phone    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}