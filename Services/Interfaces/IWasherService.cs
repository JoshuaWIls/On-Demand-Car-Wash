using GreenCarWash.DTO;

namespace GreenCarWash.Services.Interfaces
{
    public interface IWasherService
    {
        Task<AuthResponseDto>          LoginAsync(WasherLoginRequestDto dto);
        Task                           RespondToBookingAsync(int bookingId, int washerId, WasherRespondDto dto);
        Task                           CompleteWashAsync(int bookingId, int washerId, WasherCompleteDto dto);
        Task<IEnumerable<BookingResponseDto>> GetWasherBookingsAsync(int washerId);
        Task<WasherProfileResponseDto> GetProfileAsync(int washerId);
        Task<WasherProfileResponseDto> UpdateProfileAsync(int washerId, WasherUpdateProfileDto dto);
    }
}