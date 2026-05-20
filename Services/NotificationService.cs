using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Services.Interfaces;

namespace GreenCarWash.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IEmailService               _emailService;
        private readonly ICustomerRepository         _customerRepository;
        private readonly IWasherRepository           _washerRepository;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            IEmailService                emailService,
            ICustomerRepository          customerRepository,
            IWasherRepository            washerRepository,
            ILogger<NotificationService> logger)
        {
            _emailService       = emailService;
            _customerRepository = customerRepository;
            _washerRepository   = washerRepository;
            _logger             = logger;
        }

        public async Task NotifyBookingCreatedAsync(
            int customerId, int bookingId, decimal totalPrice, string location)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null) return;
            await _emailService.SendBookingConfirmationAsync(
                customer.Email, customer.FirstName, bookingId, totalPrice, location);
        }

        public async Task NotifyWashersAsync(
            int bookingId, string location, IEnumerable<int> washerIds)
        {
            foreach (var washerId in washerIds)
            {
                var washer = await _washerRepository.GetByIdAsync(washerId);
                if (washer == null) continue;
                await _emailService.SendWasherNewBookingAlertAsync(
                    washer.Email, washer.Name, bookingId, location);
            }
        }

        public async Task NotifyBookingAcceptedAsync(
            int customerId, int washerId, int bookingId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            var washer   = await _washerRepository.GetByIdAsync(washerId);
            if (customer == null || washer == null) return;
            await _emailService.SendBookingAcceptedAsync(
                customer.Email, customer.FirstName, washer.Name, bookingId);
        }

        public async Task NotifyBookingCompletedAsync(
            int customerId, int bookingId, decimal totalPrice, string? photoUrl = null)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null) return;
            await _emailService.SendBookingCompletedAsync(
                customer.Email, customer.FirstName, bookingId, totalPrice, photoUrl);
        }

        public async Task NotifyBookingCancelledAsync(int customerId, int bookingId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null) return;
            await _emailService.SendBookingCancelledAsync(
                customer.Email, customer.FirstName, bookingId);
        }

        public async Task NotifyPaymentSuccessfulAsync(
            int customerId, int washerId, int bookingId,
            decimal originalPrice, decimal discount, decimal amountCharged,
            string transactionId, string? promoCode)
        {
            // Email to customer
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer != null)
                await _emailService.SendPaymentConfirmationToCustomerAsync(
                    customer.Email, customer.FirstName, bookingId,
                    originalPrice, discount, amountCharged, transactionId, promoCode);

            // Email to washer — only if a washer was assigned
            if (washerId > 0)
            {
                var washer = await _washerRepository.GetByIdAsync(washerId);
                if (washer != null)
                    await _emailService.SendPaymentConfirmationToWasherAsync(
                        washer.Email, washer.Name, bookingId, amountCharged);
            }
        }

        public Task SendPushNotificationAsync(int userId, string message)
        {
            _logger.LogInformation("[NOTIFY] Push -> User {UserId}: {Message}", userId, message);
            return Task.CompletedTask;
        }

        public Task NotifyCustomerAsync(int customerId, string message)
        {
            _logger.LogInformation("[NOTIFY] -> Customer {CustomerId}: {Message}", customerId, message);
            return Task.CompletedTask;
        }
    }
}