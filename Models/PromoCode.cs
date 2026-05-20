namespace GreenCarWash.Models
{
    public class PromoCode
    {
        public int      PromoCodeId     { get; set; }
        public string   Code            { get; set; } = string.Empty;
        public decimal  DiscountPercent { get; set; }
        public DateTime ExpiryDate      { get; set; }
        public bool     IsActive        { get; set; } = true;
    }
}