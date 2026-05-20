using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Business logic for Wash Now and Schedule bookings, cancellations.
    /// All DAL dependencies injected via constructor.
    /// </summary>
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository   _bookingRepository;
        private readonly ICarRepository       _carRepository;
        private readonly IPackageRepository   _packageRepository;
        private readonly IAddOnRepository     _addOnRepository;
        private readonly INotificationService _notificationService;

        // Constructor Injection — repositories and services provided by DI container
        public BookingService(
            IBookingRepository   bookingRepository,
            ICarRepository       carRepository,
            IPackageRepository   packageRepository,
            IAddOnRepository     addOnRepository,
            INotificationService notificationService)
        {
            _bookingRepository   = bookingRepository;
            _carRepository       = carRepository;
            _packageRepository   = packageRepository;
            _addOnRepository     = addOnRepository;
            _notificationService = notificationService;
        }
       

        public async Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto dto)
        {
            return await BuildAndSaveBookingAsync(dto, scheduledDate: null);
        }

        public async Task<BookingResponseDto> ScheduleBookingAsync(ScheduleBookingRequestDto dto)
        {
            if (dto.ScheduledDate <= DateTime.UtcNow)
                throw new ValidationException("Scheduled date must be a future date.");

            return await BuildAndSaveBookingAsync(dto, dto.ScheduledDate);
        }

        public async Task<BookingResponseDto> GetBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Booking with id {id} was not found.");

            return MapToResponse(booking);
        }

        public async Task<bool> CancelBookingAsync(int id, int customerId)
        {
            var booking = await _bookingRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Booking with id {id} was not found.");

            if (booking.CustomerId != customerId)
                throw new UnauthorizedException("You are not authorised to cancel this booking.");

            if (booking.Status == BookingStatus.Completed || booking.Status == BookingStatus.InProgress)
                throw new BusinessRuleException("Cannot cancel a booking that is in progress or already completed.");

            await _bookingRepository.UpdateStatusAsync(id, BookingStatus.Cancelled);

            // Notify customer — booking cancellation confirmed
            await _notificationService.NotifyBookingCancelledAsync(booking.CustomerId, id);

            return true;
        }

        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByCustomerAsync(int customerId)
        {
            var bookings = await _bookingRepository.GetByCustomerIdAsync(customerId);
            return bookings.Select(MapToResponse);
        }

        // ── Private Helpers ────────────────────────────────────────────────────
        private async Task<BookingResponseDto> BuildAndSaveBookingAsync(BookingRequestDto dto, DateTime? scheduledDate)
        {
            var car = await _carRepository.GetCarByIdAsync(dto.CarId)
                ?? throw new NotFoundException($"Car with id {dto.CarId} was not found.");

            if (car.CustomerId != dto.CustomerId)
                throw new UnauthorizedException("This car does not belong to the customer.");

            var package = await _packageRepository.GetPackageByIdAsync(dto.PackageId)
                ?? throw new NotFoundException($"Package with id {dto.PackageId} was not found.");

            if (!package.IsActive)
                throw new BusinessRuleException("The selected service package is not currently active.");

            var addOns = dto.AddOnIds.Any()
                ? (await _addOnRepository.GetAddOnsByIdsAsync(dto.AddOnIds)).ToList()
                : new List<AddOn>();

            decimal totalPrice = package.Price + addOns.Sum(a => a.Price);

            var booking = new Booking
            {
                CustomerId    = dto.CustomerId,
                CarId         = dto.CarId,
                PackageId     = dto.PackageId,
                Location      = dto.Location,
                Notes         = dto.Notes,
                TotalPrice    = totalPrice,
                ScheduledDate = scheduledDate,
                Status        = BookingStatus.Pending,
                BookingAddOns = addOns.Select(a => new BookingAddOn { AddOnId = a.AddOnId }).ToList()
            };

            var created = await _bookingRepository.CreateBookingAsync(booking);

            // Notify customer — booking confirmation email
            await _notificationService.NotifyBookingCreatedAsync(
                created.CustomerId, created.BookingId, created.TotalPrice, created.Location);

            // Notify washers — washer IDs will be populated when washer assignment is implemented
            await _notificationService.NotifyWashersAsync(
                created.BookingId, created.Location, new List<int>());

            return MapToResponse(created);
        }

        private static BookingResponseDto MapToResponse(Booking b) => new()
        {
            BookingId     = b.BookingId,
            Status        = b.Status.ToString(),
            TotalPrice    = b.TotalPrice,
            ScheduledDate = b.ScheduledDate,
            WasherName    = b.Washer?.Name,
            Message       = "Booking created. Waiting for washer."
        };
    }
}