using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace GreenCarWash.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBookingRepository      _bookingRepository;
        private readonly ICustomerRepository     _customerRepository;
        private readonly IWasherRepository       _washerRepository;
        private readonly IPromoCodeRepository    _promoCodeRepository;
        private readonly INotificationService    _notificationService;
        private readonly ILogger<PaymentService> _logger;
        private readonly string                  _stripePaymentLink;

        public PaymentService(
            IBookingRepository      bookingRepository,
            ICustomerRepository     customerRepository,
            IWasherRepository       washerRepository,
            IPromoCodeRepository    promoCodeRepository,
            INotificationService    notificationService,
            ILogger<PaymentService> logger,
            IConfiguration          configuration)
        {
            _bookingRepository   = bookingRepository;
            _customerRepository  = customerRepository;
            _washerRepository    = washerRepository;
            _promoCodeRepository = promoCodeRepository;
            _notificationService = notificationService;
            _logger              = logger;

            // Loaded from appsettings.json / environment variables
            _stripePaymentLink = configuration["Stripe:PaymentLink"]
                ?? throw new InvalidOperationException("Stripe:PaymentLink is not configured.");
        }

        public async Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto dto)
        {
            // ── Validate booking ──────────────────────────────────────────────
            var booking = await _bookingRepository.GetByIdAsync(dto.BookingId)
                ?? throw new NotFoundException($"Booking {dto.BookingId} not found.");

            if (booking.CustomerId != dto.CustomerId)
                throw new UnauthorizedException("This booking does not belong to you.");

            if (booking.Status != BookingStatus.Completed)
                throw new BusinessRuleException(
                    "Payment can only be made after the wash is completed.");

            // ── Apply promo code if provided ──────────────────────────────────
            decimal originalPrice = booking.TotalPrice;
            decimal discount      = 0;
            string? usedPromoCode = null;

            if (!string.IsNullOrWhiteSpace(dto.PromoCode))
            {
                var promo = await _promoCodeRepository.GetByCodeAsync(dto.PromoCode.ToUpperInvariant())
                    ?? throw new NotFoundException(
                        $"Promo code '{dto.PromoCode}' is invalid or expired.");

                discount      = Math.Round(originalPrice * (promo.DiscountPercent / 100m), 2);
                usedPromoCode = promo.Code;

                _logger.LogInformation(
                    "[PAYMENT] Promo '{Code}' applied — {Percent}% off = ₹{Discount} discount",
                    promo.Code, promo.DiscountPercent, discount);
            }

            decimal amountCharged = originalPrice - discount;

            // ── Build Stripe URL with prefilled metadata ───────────────────────
            // Stripe Payment Links accept ?prefilled_email= and ?client_reference_id=
            // client_reference_id is surfaced in the webhook so you can match the booking.
            var stripeUrl = $"{_stripePaymentLink}" +
                            $"?client_reference_id={dto.BookingId}" +
                            $"&prefilled_email={Uri.EscapeDataString(booking.Customer?.Email ?? "")}";

            _logger.LogInformation(
                "[PAYMENT] Redirecting BookingId={BookingId} | Original=₹{Original} | " +
                "Discount=₹{Discount} | Due=₹{Charged} | StripeUrl={Url}",
                dto.BookingId, originalPrice, discount, amountCharged, stripeUrl);

            // NOTE: Emails/notifications are now sent from the Stripe webhook
            // (checkout.session.completed) once payment is confirmed — not here.

            return new PaymentResponseDto
            {
                BookingId     = dto.BookingId,
                OriginalPrice = originalPrice,
                Discount      = discount,
                AmountCharged = amountCharged,
                PromoCode     = usedPromoCode,
                TransactionId = string.Empty,   // filled by webhook after payment
                Status        = "PendingStripe",
                StripeUrl     = stripeUrl,
                Message       = discount > 0
                    ? $"Promo '{usedPromoCode}' applied — ₹{discount:F2} off. " +
                      $"You will be charged ₹{amountCharged:F2}. Redirecting to Stripe…"
                    : $"Redirecting to Stripe to complete payment of ₹{amountCharged:F2}."
            };
        }
    }
}