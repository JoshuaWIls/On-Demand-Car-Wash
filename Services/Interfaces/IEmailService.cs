namespace GreenCarWash.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string toEmail, string customerName);
        Task SendBookingConfirmationAsync(string toEmail, string customerName, int bookingId, decimal totalPrice, string location);
        Task SendBookingAcceptedAsync(string toEmail, string customerName, string washerName, int bookingId);
        Task SendBookingCompletedAsync(string toEmail, string customerName, int bookingId, decimal totalPrice, string? photoUrl = null);
        Task SendBookingCancelledAsync(string toEmail, string customerName, int bookingId);
        Task SendWasherNewBookingAlertAsync(string toEmail, string washerName, int bookingId, string location);
        Task SendPaymentConfirmationToCustomerAsync(string toEmail, string customerName, int bookingId, decimal originalPrice, decimal discount, decimal amountCharged, string transactionId, string? promoCode);
        Task SendPaymentConfirmationToWasherAsync(string toEmail, string washerName, int bookingId, decimal amountCharged);
    }
}