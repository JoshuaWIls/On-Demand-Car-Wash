using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface IReviewRepository
    {
        Task<Review> CreateReviewAsync(Review review);
        Task<IEnumerable<Review>> GetReviewsByWasherIdAsync(int washerId);
    }
}
