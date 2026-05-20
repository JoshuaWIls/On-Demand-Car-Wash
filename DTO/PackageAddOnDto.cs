namespace GreenCarWash.DTO
{
    public class PackageResponseDto
    {
        public int     PackageId   { get; set; }
        public string  Name        { get; set; } = string.Empty;
        public string  Description { get; set; } = string.Empty;
        public decimal Price       { get; set; }
        public bool    IsActive    { get; set; }
    }

    public class PackageRequestDto
    {
        public string  Name        { get; set; } = string.Empty;
        public string  Description { get; set; } = string.Empty;
        public decimal Price       { get; set; }
    }

    public class AddOnResponseDto
    {
        public int     AddOnId  { get; set; }
        public string  Name     { get; set; } = string.Empty;
        public decimal Price    { get; set; }
        public bool    IsActive { get; set; }
    }

    public class AddOnRequestDto
    {
        public string  Name  { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }

    public class AssignWasherDto
    {
        public int WasherId { get; set; }
    }

    public class CarAdminRequestDto
    {
        public string  Make     { get; set; } = string.Empty;
        public string  Model    { get; set; } = string.Empty;
        public int     Year     { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class CarAdminResponseDto
    {
        public int     CarId      { get; set; }
        public int     CustomerId { get; set; }
        public string  Make       { get; set; } = string.Empty;
        public string  Model      { get; set; } = string.Empty;
        public int     Year       { get; set; }
        public string? ImageUrl   { get; set; }
        public bool    IsActive   { get; set; }
    }

    public class PromoCodeResponseDto
    {
        public int      PromoCodeId     { get; set; }
        public string   Code            { get; set; } = string.Empty;
        public decimal  DiscountPercent { get; set; }
        public DateTime ExpiryDate      { get; set; }
        public bool     IsActive        { get; set; }
    }

    public class PromoCodeRequestDto
    {
        public string   Code            { get; set; } = string.Empty;
        public decimal  DiscountPercent { get; set; }
        public DateTime ExpiryDate      { get; set; }
    }
}