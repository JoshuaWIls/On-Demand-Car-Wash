namespace GreenCarWash.DTO
{
    public class PaymentRequestDto
    {
        public int     BookingId  { get; set; }
        public int     CustomerId { get; set; }
        public string? PromoCode  { get; set; }
    }

    public class PaymentResponseDto
    {
        public int     BookingId     { get; set; }
        public decimal OriginalPrice { get; set; }
        public decimal Discount      { get; set; }
        public decimal AmountCharged { get; set; }
        public string? PromoCode     { get; set; }
        public string  TransactionId { get; set; } = string.Empty;
        public string  Status        { get; set; } = string.Empty;
        public string  Message       { get; set; } = string.Empty;

        // ── NEW ──────────────────────────────────────────────────────────────
        /// <summary>Frontend should redirect the user to this URL to complete payment.</summary>
        public string StripeUrl { get; set; } = string.Empty;
    }
}