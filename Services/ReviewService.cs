using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Business logic for submitting and fetching reviews.
    /// All DAL dependencies injected via constructor.
    /// </summary>
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IWasherRepository _washerRepository;

        // Constructor Injection — repositories provided by DI container
        public ReviewService(
            IReviewRepository reviewRepository,
            IBookingRepository bookingRepository,
            IWasherRepository washerRepository)
        {
            _reviewRepository  = reviewRepository;
            _bookingRepository = bookingRepository;
            _washerRepository  = washerRepository;
        }

        public async Task<ReviewResponseDto> SubmitReviewAsync(ReviewRequestDto dto)
        {
            var booking = await _bookingRepository.GetByIdAsync(dto.BookingId)
                ?? throw new NotFoundException($"Booking with id {dto.BookingId} was not found.");

            if (booking.Status != BookingStatus.Completed)
                throw new BusinessRuleException("Reviews can only be submitted for completed bookings.");

            if (booking.CustomerId != dto.ReviewerId)
                throw new UnauthorizedException("This booking does not belong to the reviewer.");

            var review = new Review
            {
                BookingId  = dto.BookingId,
                ReviewerId = dto.ReviewerId,
                RevieweeId = dto.RevieweeId,
                Rating     = dto.Rating,
                Comment    = dto.Comment
            };

            var created = await _reviewRepository.CreateReviewAsync(review);

            // Recalculate washer's average rating
            if (booking.WasherId.HasValue)
            {
                var allReviews = (await _reviewRepository.GetReviewsByWasherIdAsync(booking.WasherId.Value)).ToList();
                var washer     = await _washerRepository.GetByIdAsync(booking.WasherId.Value);

                if (washer != null && allReviews.Any())
                {
                    washer.AverageRating = Math.Round((decimal)allReviews.Average(r => r.Rating), 2);
                    await _washerRepository.UpdateAsync(washer);
                }
            }

            return new ReviewResponseDto
            {
                ReviewId  = created.ReviewId,
                BookingId = created.BookingId,
                Rating    = created.Rating,
                Message   = "Review submitted successfully."
            };
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByWasherAsync(int washerId)
        {
            var reviews = await _reviewRepository.GetReviewsByWasherIdAsync(washerId);
            return reviews.Select(r => new ReviewResponseDto
            {
                ReviewId  = r.ReviewId,
                BookingId = r.BookingId,
                Rating    = r.Rating
            });
        }
    }
}
