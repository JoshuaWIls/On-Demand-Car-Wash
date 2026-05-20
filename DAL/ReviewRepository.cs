using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    /// <summary>
    /// Implements IReviewRepository.
    /// ApplicationContext is injected via constructor (Dependency Injection).
    /// Handles all data access for the T_REVIEWS table.
    /// </summary>
    public class ReviewRepository : IReviewRepository
    {
        private readonly ApplicationContext _context;

        // Constructor Injection — ApplicationContext provided by DI container
        public ReviewRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Review> CreateReviewAsync(Review review)
        {
            await _context.T_REVIEWS.AddAsync(review);
            await _context.SaveChangesAsync();
            return review;
        }

        public async Task<IEnumerable<Review>> GetReviewsByWasherIdAsync(int washerId)
        {
            return await _context.T_REVIEWS
                .AsNoTracking()
                .Include(r => r.Booking)
                .Where(r => r.RevieweeId == washerId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();
        }
    }
}
