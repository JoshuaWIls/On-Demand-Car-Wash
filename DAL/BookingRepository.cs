using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    /// <summary>
    /// Implements IBookingRepository.
    /// ApplicationContext is injected via constructor (Dependency Injection).
    /// Handles all data access for T_BOOKINGS and T_BOOKING_ADDONS tables.
    /// </summary>
    public class BookingRepository : IBookingRepository
    {
        private readonly ApplicationContext _context;

        // Constructor Injection — ApplicationContext provided by DI container
        public BookingRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            await _context.T_BOOKINGS.AddAsync(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _context.T_BOOKINGS
                .Include(b => b.Customer)
                .Include(b => b.Washer)
                .Include(b => b.Car)
                .Include(b => b.Package)
                .Include(b => b.BookingAddOns)
                    .ThenInclude(ba => ba.AddOn)
                .FirstOrDefaultAsync(b => b.BookingId == id);
        }

        public async Task UpdateStatusAsync(int bookingId, BookingStatus status, int? washerId = null)
        {
            var booking = await _context.T_BOOKINGS.FindAsync(bookingId)
                ?? throw new KeyNotFoundException($"Booking with id {bookingId} was not found.");

            booking.Status = status;

            if (washerId.HasValue)
                booking.WasherId = washerId;

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Booking>> GetByCustomerIdAsync(int customerId)
        {
            return await _context.T_BOOKINGS
                .AsNoTracking()
                .Where(b => b.CustomerId == customerId)
                .Include(b => b.Package)
                .Include(b => b.Washer)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetByWasherIdAsync(int washerId)
        {
            return await _context.T_BOOKINGS
                .AsNoTracking()
                .Where(b => b.WasherId == washerId)
                .Include(b => b.Customer)
                .Include(b => b.Package)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _context.T_BOOKINGS
                .AsNoTracking()
                .Include(b => b.Customer)
                .Include(b => b.Washer)
                .Include(b => b.Package)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();
        }
    }
}
