using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Business logic for washer login, booking responses, wash completion, and profile management.
    /// All DAL dependencies injected via constructor.
    /// </summary>
    public class WasherService : IWasherService
    {
        private readonly IWasherRepository       _washerRepository;
        private readonly IBookingRepository      _bookingRepository;
        private readonly INotificationService    _notificationService;
        private readonly IJwtTokenService        _jwtTokenService;
        private readonly IPasswordHasher<object> _passwordHasher;
        private readonly ILogger<WasherService>  _logger;

        public WasherService(
            IWasherRepository       washerRepository,
            IBookingRepository      bookingRepository,
            INotificationService    notificationService,
            IJwtTokenService        jwtTokenService,
            IPasswordHasher<object> passwordHasher,
            ILogger<WasherService>  logger)
        {
            _washerRepository    = washerRepository;
            _bookingRepository   = bookingRepository;
            _notificationService = notificationService;
            _jwtTokenService     = jwtTokenService;
            _passwordHasher      = passwordHasher;
            _logger              = logger;
        }

        public async Task<AuthResponseDto> LoginAsync(WasherLoginRequestDto dto)
        {
            var washer = await _washerRepository.GetByEmailAsync(dto.Email)
                ?? throw new UnauthorizedException("Invalid email or password.");

            if (!washer.IsActive)
                throw new UnauthorizedException("Your account has been deactivated. Please contact admin.");

            var result = _passwordHasher.VerifyHashedPassword(null!, washer.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedException("Invalid email or password.");

            _logger.LogInformation("[WASHER] Login successful for WasherId={WasherId}", washer.WasherId);
            var token = _jwtTokenService.GenerateToken(washer.WasherId, "Washer");
            return new AuthResponseDto { UserId = washer.WasherId, Role = "Washer", Token = token };
        }

        public async Task RespondToBookingAsync(int bookingId, int washerId, WasherRespondDto dto)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId)
                ?? throw new NotFoundException($"Booking with id {bookingId} was not found.");

            if (booking.Status != BookingStatus.Pending)
                throw new ConflictException("Only bookings in Pending status can be responded to.");

            bool isAccepting = dto.Action.Equals("Accept", StringComparison.OrdinalIgnoreCase);
            var newStatus    = isAccepting ? BookingStatus.Accepted : BookingStatus.Declined;
            var washerIdArg  = isAccepting ? (int?)washerId : null;

            await _bookingRepository.UpdateStatusAsync(bookingId, newStatus, washerIdArg);

            if (isAccepting)
            {
                _logger.LogInformation("[WASHER] Booking {BookingId} accepted by WasherId={WasherId}", bookingId, washerId);
                await _notificationService.NotifyBookingAcceptedAsync(booking.CustomerId, washerId, bookingId);
            }
            else
            {
                _logger.LogInformation("[WASHER] Booking {BookingId} declined by WasherId={WasherId}", bookingId, washerId);
            }
        }

        public async Task CompleteWashAsync(int bookingId, int washerId, WasherCompleteDto dto)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId)
                ?? throw new NotFoundException($"Booking with id {bookingId} was not found.");

            if (booking.WasherId != washerId)
                throw new UnauthorizedException("You are not assigned to this booking.");

            if (booking.Status != BookingStatus.Accepted && booking.Status != BookingStatus.InProgress)
                throw new BusinessRuleException("Booking must be in Accepted or InProgress status to be completed.");

            await _bookingRepository.UpdateStatusAsync(bookingId, BookingStatus.Completed);

            _logger.LogInformation("[WASHER] Booking {BookingId} completed by WasherId={WasherId}", bookingId, washerId);

            await _notificationService.NotifyBookingCompletedAsync(
                booking.CustomerId, bookingId, booking.TotalPrice, dto.PhotoUrl);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetWasherBookingsAsync(int washerId)
        {
            var bookings = await _bookingRepository.GetByWasherIdAsync(washerId);
            return bookings.Select(b => new BookingResponseDto
            {
                BookingId     = b.BookingId,
                Status        = b.Status.ToString(),
                TotalPrice    = b.TotalPrice,
                ScheduledDate = b.ScheduledDate
            });
        }

        public async Task<WasherProfileResponseDto> GetProfileAsync(int washerId)
        {
            var washer = await _washerRepository.GetByIdAsync(washerId)
                ?? throw new NotFoundException($"Washer with id {washerId} was not found.");
            return MapToProfileDto(washer);
        }

        public async Task<WasherProfileResponseDto> UpdateProfileAsync(int washerId, WasherUpdateProfileDto dto)
        {
            var existing = await _washerRepository.GetByIdAsync(washerId)
                ?? throw new NotFoundException($"Washer with id {washerId} was not found.");

            var updated = new Washer
            {
                WasherId          = existing.WasherId,
                Name              = dto.Name,
                Email             = existing.Email,
                Phone             = dto.Phone,
                ProfilePictureUrl = dto.ProfilePictureUrl ?? existing.ProfilePictureUrl,
                PasswordHash      = existing.PasswordHash,
                AverageRating     = existing.AverageRating,
                IsActive          = existing.IsActive
            };

            var saved = await _washerRepository.UpdateAsync(updated);
            _logger.LogInformation("[WASHER] Profile updated for WasherId={WasherId}", washerId);
            return MapToProfileDto(saved);
        }

        private static WasherProfileResponseDto MapToProfileDto(Washer w) => new()
        {
            WasherId          = w.WasherId,
            Name              = w.Name,
            Email             = w.Email,
            Phone             = w.Phone,
            ProfilePictureUrl = w.ProfilePictureUrl,
            AverageRating     = w.AverageRating,
            IsActive          = w.IsActive
        };
    }
}
