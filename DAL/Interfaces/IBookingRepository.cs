using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<Booking?> GetByIdAsync(int id);
        Task UpdateStatusAsync(int bookingId, BookingStatus status, int? washerId = null);
        Task<IEnumerable<Booking>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Booking>> GetByWasherIdAsync(int washerId);
        Task<IEnumerable<Booking>> GetAllAsync();
    }
}
