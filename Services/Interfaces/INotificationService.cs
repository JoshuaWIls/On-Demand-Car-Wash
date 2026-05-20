namespace GreenCarWash.Services.Interfaces
{
    public interface INotificationService
    {
        Task NotifyBookingCreatedAsync(int customerId, int bookingId, decimal totalPrice, string location);
        Task NotifyWashersAsync(int bookingId, string location, IEnumerable<int> washerIds);
        Task NotifyBookingAcceptedAsync(int customerId, int washerId, int bookingId);
        Task NotifyBookingCompletedAsync(int customerId, int bookingId, decimal totalPrice, string? photoUrl = null);
        Task NotifyBookingCancelledAsync(int customerId, int bookingId);
        Task NotifyPaymentSuccessfulAsync(int customerId, int washerId, int bookingId, decimal originalPrice, decimal discount, decimal amountCharged, string transactionId, string? promoCode);
        Task SendPushNotificationAsync(int userId, string message);
        Task NotifyCustomerAsync(int customerId, string message);
    }
}