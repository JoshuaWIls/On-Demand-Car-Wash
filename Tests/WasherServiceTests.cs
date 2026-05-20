using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class WasherServiceTests
    {
        private Mock<IWasherRepository>       _washerRepoMock  = null!;
        private Mock<IBookingRepository>      _bookingRepoMock = null!;
        private Mock<INotificationService>    _notifMock       = null!;
        private Mock<IJwtTokenService>        _jwtMock         = null!;
        private Mock<IPasswordHasher<object>> _hasherMock      = null!;
        private Mock<ILogger<WasherService>>  _loggerMock      = null!;
        private WasherService                 _service         = null!;

        [SetUp]
        public void SetUp()
        {
            _washerRepoMock  = new Mock<IWasherRepository>();
            _bookingRepoMock = new Mock<IBookingRepository>();
            _notifMock       = new Mock<INotificationService>();
            _jwtMock         = new Mock<IJwtTokenService>();
            _hasherMock      = new Mock<IPasswordHasher<object>>();
            _loggerMock      = new Mock<ILogger<WasherService>>();

            _service = new WasherService(
                _washerRepoMock.Object,
                _bookingRepoMock.Object,
                _notifMock.Object,
                _jwtMock.Object,
                _hasherMock.Object,
                _loggerMock.Object);
        }

        // ── Login ─────────────────────────────────────────────────────────────

        [Test]
        public async Task Login_ValidCredentials_ReturnsAuthResponseWithWasherRole()
        {
            var washer = new Washer { WasherId = 10, Email = "ravi@greencarwash.com", PasswordHash = "hash", IsActive = true };
            _washerRepoMock.Setup(r => r.GetByEmailAsync("ravi@greencarwash.com")).ReturnsAsync(washer);
            _hasherMock.Setup(h => h.VerifyHashedPassword(null!, "hash", "Washer@123"))
                .Returns(PasswordVerificationResult.Success);
            _jwtMock.Setup(j => j.GenerateToken(10, "Washer")).Returns("mock-token");

            var result = await _service.LoginAsync(new WasherLoginRequestDto
            {
                Email = "ravi@greencarwash.com", Password = "Washer@123"
            });

            Assert.That(result.Token,  Is.EqualTo("mock-token"));
            Assert.That(result.Role,   Is.EqualTo("Washer"));
            Assert.That(result.UserId, Is.EqualTo(10));
        }

        [Test]
        public void Login_WrongPassword_ThrowsUnauthorizedException()
        {
            var washer = new Washer { WasherId = 10, Email = "ravi@greencarwash.com", PasswordHash = "hash", IsActive = true };
            _washerRepoMock.Setup(r => r.GetByEmailAsync("ravi@greencarwash.com")).ReturnsAsync(washer);
            _hasherMock.Setup(h => h.VerifyHashedPassword(null!, "hash", "wrong"))
                .Returns(PasswordVerificationResult.Failed);

            Assert.ThrowsAsync<UnauthorizedException>(() =>
                _service.LoginAsync(new WasherLoginRequestDto
                {
                    Email = "ravi@greencarwash.com", Password = "wrong"
                }));
        }

        [Test]
        public void Login_UnknownEmail_ThrowsUnauthorizedException()
        {
            _washerRepoMock.Setup(r => r.GetByEmailAsync("ghost@greencarwash.com"))
                .ReturnsAsync((Washer?)null);

            Assert.ThrowsAsync<UnauthorizedException>(() =>
                _service.LoginAsync(new WasherLoginRequestDto
                {
                    Email = "ghost@greencarwash.com", Password = "Washer@123"
                }));
        }

        [Test]
        public void Login_InactiveWasher_ThrowsUnauthorizedException()
        {
            // Covers: Active/Inactive washer — deactivated washer cannot login
            var washer = new Washer { WasherId = 10, Email = "ravi@greencarwash.com", PasswordHash = "hash", IsActive = false };
            _washerRepoMock.Setup(r => r.GetByEmailAsync("ravi@greencarwash.com")).ReturnsAsync(washer);

            Assert.ThrowsAsync<UnauthorizedException>(() =>
                _service.LoginAsync(new WasherLoginRequestDto
                {
                    Email = "ravi@greencarwash.com", Password = "Washer@123"
                }));
        }

        // ── Respond to Booking ────────────────────────────────────────────────

        [Test]
        public async Task RespondToBooking_Accept_UpdatesStatusAndNotifiesCustomer()
        {
            var booking = new Booking { BookingId = 1, CustomerId = 5, Status = BookingStatus.Pending };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(booking);
            _bookingRepoMock.Setup(r => r.UpdateStatusAsync(1, BookingStatus.Accepted, 10)).Returns(Task.CompletedTask);
            _notifMock.Setup(n => n.NotifyBookingAcceptedAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            await _service.RespondToBookingAsync(1, washerId: 10, new WasherRespondDto { Action = "Accept" });

            _bookingRepoMock.Verify(r => r.UpdateStatusAsync(1, BookingStatus.Accepted, 10), Times.Once);
            _notifMock.Verify(n => n.NotifyBookingAcceptedAsync(5, 10, 1), Times.Once);
        }

        [Test]
        public async Task RespondToBooking_Decline_UpdatesStatusAndDoesNotNotify()
        {
            var booking = new Booking { BookingId = 2, CustomerId = 5, Status = BookingStatus.Pending };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(booking);
            _bookingRepoMock.Setup(r => r.UpdateStatusAsync(2, BookingStatus.Declined, null)).Returns(Task.CompletedTask);

            await _service.RespondToBookingAsync(2, washerId: 10, new WasherRespondDto { Action = "Decline" });

            _bookingRepoMock.Verify(r => r.UpdateStatusAsync(2, BookingStatus.Declined, null), Times.Once);
            _notifMock.Verify(n => n.NotifyBookingAcceptedAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [Test]
        public void RespondToBooking_AlreadyAccepted_ThrowsConflictException()
        {
            var booking = new Booking { BookingId = 4, Status = BookingStatus.Accepted };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(booking);

            Assert.ThrowsAsync<ConflictException>(() =>
                _service.RespondToBookingAsync(4, washerId: 10, new WasherRespondDto { Action = "Accept" }));
        }

        [Test]
        public void RespondToBooking_BookingNotFound_ThrowsNotFoundException()
        {
            _bookingRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Booking?)null);

            Assert.ThrowsAsync<NotFoundException>(() =>
                _service.RespondToBookingAsync(999, washerId: 10, new WasherRespondDto { Action = "Accept" }));
        }

        // ── Complete Wash ─────────────────────────────────────────────────────

        [Test]
        public async Task CompleteWash_ValidBooking_UpdatesStatusAndSendsInvoice()
        {
            // Covers: Invoice Generation — completion sends invoice email with photo
            var booking = new Booking
            {
                BookingId  = 3, CustomerId = 5, WasherId = 10,
                Status     = BookingStatus.Accepted, TotalPrice = 25.00m
            };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(booking);
            _bookingRepoMock.Setup(r => r.UpdateStatusAsync(3, BookingStatus.Completed, null)).Returns(Task.CompletedTask);
            _notifMock.Setup(n => n.NotifyBookingCompletedAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<string?>()))
                .Returns(Task.CompletedTask);

            await _service.CompleteWashAsync(3, washerId: 10, new WasherCompleteDto { PhotoUrl = "https://img/wash3.jpg" });

            _bookingRepoMock.Verify(r => r.UpdateStatusAsync(3, BookingStatus.Completed, null), Times.Once);
            _notifMock.Verify(n => n.NotifyBookingCompletedAsync(5, 3, 25.00m, "https://img/wash3.jpg"), Times.Once);
        }

        [Test]
        public void CompleteWash_WrongWasher_ThrowsUnauthorizedException()
        {
            var booking = new Booking { BookingId = 3, CustomerId = 5, WasherId = 99, Status = BookingStatus.Accepted };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(booking);

            Assert.ThrowsAsync<UnauthorizedException>(() =>
                _service.CompleteWashAsync(3, washerId: 10, new WasherCompleteDto()));
        }

        [Test]
        public void CompleteWash_PendingBooking_ThrowsBusinessRuleException()
        {
            var booking = new Booking { BookingId = 5, CustomerId = 5, WasherId = 10, Status = BookingStatus.Pending };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(booking);

            Assert.ThrowsAsync<BusinessRuleException>(() =>
                _service.CompleteWashAsync(5, washerId: 10, new WasherCompleteDto()));
        }

        // ── My Orders ─────────────────────────────────────────────────────────

        [Test]
        public async Task GetWasherBookings_ReturnsCurrentAndPastOrders()
        {
            var bookings = new List<Booking>
            {
                new() { BookingId = 1, WasherId = 10, Status = BookingStatus.Accepted,   TotalPrice = 30m },
                new() { BookingId = 2, WasherId = 10, Status = BookingStatus.Completed,  TotalPrice = 20m },
                new() { BookingId = 3, WasherId = 10, Status = BookingStatus.Cancelled,  TotalPrice = 40m },
                new() { BookingId = 4, WasherId = 10, Status = BookingStatus.InProgress, TotalPrice = 25m }
            };
            _bookingRepoMock.Setup(r => r.GetByWasherIdAsync(10)).ReturnsAsync(bookings);

            var result = (await _service.GetWasherBookingsAsync(10)).ToList();

            Assert.That(result.Count, Is.EqualTo(4));
            Assert.That(result.Count(b => b.Status is "Accepted" or "InProgress"), Is.EqualTo(2));
            Assert.That(result.Count(b => b.Status is "Completed" or "Cancelled"),  Is.EqualTo(2));
        }

        // ── Profile ───────────────────────────────────────────────────────────

        [Test]
        public async Task GetProfile_ValidWasher_ReturnsProfileDto()
        {
            // Covers: Profile — washer can view their profile info and rating
            var washer = new Washer
            {
                WasherId = 10, Name = "Ravi Kumar", Email = "ravi@greencarwash.com",
                Phone = "9876543210", AverageRating = 4.5m, IsActive = true,
                ProfilePictureUrl = "https://img/ravi.jpg"
            };
            _washerRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(washer);

            var result = await _service.GetProfileAsync(10);

            Assert.That(result.Name,              Is.EqualTo("Ravi Kumar"));
            Assert.That(result.AverageRating,     Is.EqualTo(4.5m));
            Assert.That(result.ProfilePictureUrl, Is.EqualTo("https://img/ravi.jpg"));
        }

        [Test]
        public async Task UpdateProfile_ValidData_UpdatesNamePhoneAndPicture()
        {
            // Covers: Profile — washer can update profile picture and contact info
            var existing = new Washer
            {
                WasherId = 10, Name = "Ravi", Email = "ravi@greencarwash.com",
                Phone = "9876543210", PasswordHash = "hash", AverageRating = 4.0m, IsActive = true
            };
            _washerRepoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(existing);
            _washerRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Washer>()))
                .ReturnsAsync((Washer w) => w);

            var dto = new WasherUpdateProfileDto
            {
                Name = "Ravi Kumar", Phone = "9999999999",
                ProfilePictureUrl = "https://img/newpic.jpg"
            };

            var result = await _service.UpdateProfileAsync(10, dto);

            Assert.That(result.Name,              Is.EqualTo("Ravi Kumar"));
            Assert.That(result.Phone,             Is.EqualTo("9999999999"));
            Assert.That(result.ProfilePictureUrl, Is.EqualTo("https://img/newpic.jpg"));
        }

        [Test]
        public void GetProfile_WasherNotFound_ThrowsNotFoundException()
        {
            _washerRepoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Washer?)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.GetProfileAsync(999));
        }
    }
}
