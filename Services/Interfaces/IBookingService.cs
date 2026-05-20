using GreenCarWash.DTO;

namespace GreenCarWash.Services.Interfaces
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto dto);
        Task<BookingResponseDto> ScheduleBookingAsync(ScheduleBookingRequestDto dto);
        Task<BookingResponseDto> GetBookingAsync(int id);
        Task<bool> CancelBookingAsync(int id, int customerId);
        Task<IEnumerable<BookingResponseDto>> GetBookingsByCustomerAsync(int customerId);
    }
}
