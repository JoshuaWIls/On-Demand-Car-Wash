using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services;
using Moq;
using NUnit.Framework;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private Mock<IReviewRepository>  _reviewRepoMock  = null!;
        private Mock<IBookingRepository> _bookingRepoMock = null!;
        private Mock<IWasherRepository>  _washerRepoMock  = null!;
        private ReviewService            _service         = null!;

        [SetUp]
        public void SetUp()
        {
            _reviewRepoMock  = new Mock<IReviewRepository>();
            _bookingRepoMock = new Mock<IBookingRepository>();
            _washerRepoMock  = new Mock<IWasherRepository>();

            _service = new ReviewService(
                _reviewRepoMock.Object,
                _bookingRepoMock.Object,
                _washerRepoMock.Object);
        }

        // ── Submit Review ─────────────────────────────────────────────────────

        [Test]
        public async Task SubmitReview_CompletedBooking_ReturnsReviewResponseDto()
        {
            // Covers: Ratings & Reviews — successful review after completed wash
            var dto     = new ReviewRequestDto { BookingId = 301, ReviewerId = 5, RevieweeId = 10, Rating = 5, Comment = "Great!" };
            var booking = new Booking { BookingId = 301, CustomerId = 5, WasherId = 10, Status = BookingStatus.Completed };

            _bookingRepoMock.Setup(r => r.GetByIdAsync(301)).ReturnsAsync(booking);
            _reviewRepoMock.Setup(r => r.CreateReviewAsync(It.IsAny<Review>()))
                .ReturnsAsync((Review rv) => { rv.ReviewId = 88; return rv; });
            _reviewRepoMock.Setup(r => r.GetReviewsByWasherIdAsync(10))
                .ReturnsAsync(new List<Review> { new() { Rating = 5 } });
            _washerRepoMock.Setup(r => r.GetByIdAsync(10))
                .ReturnsAsync(new Washer { WasherId = 10 });
            _washerRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Washer>()))
                .ReturnsAsync(new Washer());

            var result = await _service.SubmitReviewAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Rating,  Is.EqualTo(5));
            Assert.That(result.Message, Is.EqualTo("Review submitted successfully."));
        }

        [Test]
        public async Task SubmitReview_UpdatesWasherAverageRating()
        {
            // Covers: Profile — washer average rating recalculated after each review
            var dto     = new ReviewRequestDto { BookingId = 301, ReviewerId = 5, RevieweeId = 10, Rating = 4, Comment = "Good" };
            var booking = new Booking { BookingId = 301, CustomerId = 5, WasherId = 10, Status = BookingStatus.Completed };
            var washer  = new Washer { WasherId = 10, AverageRating = 0 };

            _bookingRepoMock.Setup(r => r.GetByIdAsync(301)).ReturnsAsync(booking);
            _reviewRepoMock.Setup(r => r.CreateReviewAsync(It.IsAny<Review>()))
                .ReturnsAsync((Review rv) => { rv.ReviewId = 89; return rv; });
            _reviewRepoMock.Setup(r => r.GetReviewsByWasherIdAsync(10))
                .ReturnsAsync(new List<Review> { new() { Rating = 4 }, new() { Rating = 5 } });
            _washerRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(washer);
            _washerRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Washer>()))
                .ReturnsAsync((Washer w) => w);

            await _service.SubmitReviewAsync(dto);

            // Average of [4, 5] = 4.5
            _washerRepoMock.Verify(r => r.UpdateAsync(
                It.Is<Washer>(w => w.AverageRating == 4.5m)), Times.Once);
        }

        [Test]
        public void SubmitReview_NotCompletedBooking_ThrowsBusinessRuleException()
        {
            // Covers: Ratings & Reviews — review only allowed after completed wash
            var dto     = new ReviewRequestDto { BookingId = 302, ReviewerId = 5, RevieweeId = 10, Rating = 4 };
            var booking = new Booking { BookingId = 302, CustomerId = 5, Status = BookingStatus.Pending };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(302)).ReturnsAsync(booking);

            Assert.ThrowsAsync<BusinessRuleException>(() => _service.SubmitReviewAsync(dto));
        }

        [Test]
        public void SubmitReview_WrongCustomer_ThrowsUnauthorizedException()
        {
            // Covers: Ratings & Reviews — only the booking's customer can review
            var dto     = new ReviewRequestDto { BookingId = 303, ReviewerId = 99, RevieweeId = 10, Rating = 4 };
            var booking = new Booking { BookingId = 303, CustomerId = 5, Status = BookingStatus.Completed };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(303)).ReturnsAsync(booking);

            Assert.ThrowsAsync<UnauthorizedException>(() => _service.SubmitReviewAsync(dto));
        }

        [Test]
        public void SubmitReview_BookingNotFound_ThrowsNotFoundException()
        {
            var dto = new ReviewRequestDto { BookingId = 999, ReviewerId = 5, RevieweeId = 10, Rating = 3 };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Booking?)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.SubmitReviewAsync(dto));
        }

        // ── Get Reviews ───────────────────────────────────────────────────────

        [Test]
        public async Task GetReviewsByWasher_ReturnsAllReviewsForWasher()
        {
            // Covers: Profile — customers can view washer ratings and reviews
            var reviews = new List<Review>
            {
                new() { ReviewId = 1, RevieweeId = 10, Rating = 5, Comment = "Excellent!" },
                new() { ReviewId = 2, RevieweeId = 10, Rating = 4, Comment = "Good job"   },
                new() { ReviewId = 3, RevieweeId = 10, Rating = 3, Comment = "Average"    }
            };
            _reviewRepoMock.Setup(r => r.GetReviewsByWasherIdAsync(10)).ReturnsAsync(reviews);

            var result = (await _service.GetReviewsByWasherAsync(10)).ToList();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.Average(r => r.Rating), Is.EqualTo(4.0).Within(0.01));
        }
    }
}
