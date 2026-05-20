using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services;
using GreenCarWash.Services.Interfaces;
using Moq;
using NUnit.Framework;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class BookingServiceTests
    {
        private Mock<IBookingRepository>   _bookingRepoMock = null!;
        private Mock<ICarRepository>       _carRepoMock     = null!;
        private Mock<IPackageRepository>   _packageRepoMock = null!;
        private Mock<IAddOnRepository>     _addOnRepoMock   = null!;
        private Mock<INotificationService> _notifMock       = null!;
        private BookingService             _service         = null!;

        [SetUp]
        public void SetUp()
        {
            _bookingRepoMock = new Mock<IBookingRepository>();
            _carRepoMock     = new Mock<ICarRepository>();
            _packageRepoMock = new Mock<IPackageRepository>();
            _addOnRepoMock   = new Mock<IAddOnRepository>();
            _notifMock       = new Mock<INotificationService>();

            _service = new BookingService(
                _bookingRepoMock.Object,
                _carRepoMock.Object,
                _packageRepoMock.Object,
                _addOnRepoMock.Object,
                _notifMock.Object);
        }

        // ── Wash Now ──────────────────────────────────────────────────────────

        [Test]
        public async Task CreateBooking_ValidInput_ReturnsBookingWithPendingStatus()
        {
            var dto = new BookingRequestDto
            {
                CustomerId = 5, CarId = 3, PackageId = 2,
                AddOnIds   = new List<int> { 1 },
                Location   = "42 Oak Street, Austin TX"
            };

            _carRepoMock.Setup(r => r.GetCarByIdAsync(3))
                .ReturnsAsync(new Car { CarId = 3, CustomerId = 5 });
            _packageRepoMock.Setup(r => r.GetPackageByIdAsync(2))
                .ReturnsAsync(new ServicePackage { PackageId = 2, Price = 30m, IsActive = true });
            _addOnRepoMock.Setup(r => r.GetAddOnsByIdsAsync(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync(new List<AddOn> { new() { AddOnId = 1, Price = 10m, IsActive = true } });
            _bookingRepoMock.Setup(r => r.CreateBookingAsync(It.IsAny<Booking>()))
                .ReturnsAsync((Booking b) => { b.BookingId = 301; return b; });
            _notifMock.Setup(n => n.NotifyBookingCreatedAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _notifMock.Setup(n => n.NotifyWashersAsync(
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<IEnumerable<int>>()))
                .Returns(Task.CompletedTask);

            var result = await _service.CreateBookingAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("Pending"));
            Assert.That(result.TotalPrice, Is.EqualTo(40m));
        }

        [Test]
        public async Task CreateBooking_NoAddOns_PriceEqualsPackageOnly()
        {
            var dto = new BookingRequestDto
            {
                CustomerId = 5, CarId = 3, PackageId = 2,
                AddOnIds   = new List<int>(),
                Location   = "42 Oak Street"
            };

            _carRepoMock.Setup(r => r.GetCarByIdAsync(3))
                .ReturnsAsync(new Car { CarId = 3, CustomerId = 5 });
            _packageRepoMock.Setup(r => r.GetPackageByIdAsync(2))
                .ReturnsAsync(new ServicePackage { PackageId = 2, Price = 30m, IsActive = true });
            _addOnRepoMock.Setup(r => r.GetAddOnsByIdsAsync(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync(new List<AddOn>());
            _bookingRepoMock.Setup(r => r.CreateBookingAsync(It.IsAny<Booking>()))
                .ReturnsAsync((Booking b) => { b.BookingId = 302; return b; });
            _notifMock.Setup(n => n.NotifyBookingCreatedAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _notifMock.Setup(n => n.NotifyWashersAsync(
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<IEnumerable<int>>()))
                .Returns(Task.CompletedTask);

            var result = await _service.CreateBookingAsync(dto);

            Assert.That(result.TotalPrice, Is.EqualTo(30m));
        }

        [Test]
        public void CreateBooking_InvalidCarId_ThrowsNotFoundException()
        {
            var dto = new BookingRequestDto { CustomerId = 5, CarId = -1, PackageId = 2, Location = "Test" };
            _carRepoMock.Setup(r => r.GetCarByIdAsync(-1)).ReturnsAsync((Car?)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.CreateBookingAsync(dto));
        }

        [Test]
        public void CreateBooking_CarNotOwnedByCustomer_ThrowsUnauthorizedException()
        {
            var dto = new BookingRequestDto { CustomerId = 5, CarId = 3, PackageId = 2, Location = "Test" };
            _carRepoMock.Setup(r => r.GetCarByIdAsync(3))
                .ReturnsAsync(new Car { CarId = 3, CustomerId = 99 });

            Assert.ThrowsAsync<UnauthorizedException>(() => _service.CreateBookingAsync(dto));
        }

        [Test]
        public void CreateBooking_InactivePackage_ThrowsBusinessRuleException()
        {
            // Covers: Service Plan Management — inactive plans cannot be booked
            var dto = new BookingRequestDto { CustomerId = 5, CarId = 3, PackageId = 2, Location = "Test" };
            _carRepoMock.Setup(r => r.GetCarByIdAsync(3))
                .ReturnsAsync(new Car { CarId = 3, CustomerId = 5 });
            _packageRepoMock.Setup(r => r.GetPackageByIdAsync(2))
                .ReturnsAsync(new ServicePackage { PackageId = 2, Price = 30m, IsActive = false });

            Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateBookingAsync(dto));
        }

        // ── Schedule Booking ──────────────────────────────────────────────────

        [Test]
        public void ScheduleBooking_PastDate_ThrowsValidationException()
        {
            var dto = new ScheduleBookingRequestDto
            {
                CustomerId    = 5, CarId = 3, PackageId = 2,
                Location      = "Test Location",
                ScheduledDate = DateTime.UtcNow.AddDays(-1)
            };

            Assert.ThrowsAsync<ValidationException>(() => _service.ScheduleBookingAsync(dto));
        }

        [Test]
        public async Task ScheduleBooking_FutureDate_ReturnsBookingWithScheduledDate()
        {
            var futureDate = DateTime.UtcNow.AddDays(2);
            var dto = new ScheduleBookingRequestDto
            {
                CustomerId    = 5, CarId = 3, PackageId = 2,
                Location      = "Test Location",
                ScheduledDate = futureDate,
                AddOnIds      = new List<int>()
            };

            _carRepoMock.Setup(r => r.GetCarByIdAsync(3))
                .ReturnsAsync(new Car { CarId = 3, CustomerId = 5 });
            _packageRepoMock.Setup(r => r.GetPackageByIdAsync(2))
                .ReturnsAsync(new ServicePackage { PackageId = 2, Price = 20m, IsActive = true });
            _addOnRepoMock.Setup(r => r.GetAddOnsByIdsAsync(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync(new List<AddOn>());
            _bookingRepoMock.Setup(r => r.CreateBookingAsync(It.IsAny<Booking>()))
                .ReturnsAsync((Booking b) => { b.BookingId = 303; b.ScheduledDate = futureDate; return b; });
            _notifMock.Setup(n => n.NotifyBookingCreatedAsync(
                    It.IsAny<int>(), It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            _notifMock.Setup(n => n.NotifyWashersAsync(
                    It.IsAny<int>(), It.IsAny<string>(), It.IsAny<IEnumerable<int>>()))
                .Returns(Task.CompletedTask);

            var result = await _service.ScheduleBookingAsync(dto);

            Assert.That(result.ScheduledDate, Is.EqualTo(futureDate));
        }

        // ── Cancel Booking ────────────────────────────────────────────────────

        [Test]
        public void CancelBooking_NotOwnedByCustomer_ThrowsUnauthorizedException()
        {
            var booking = new Booking { BookingId = 1, CustomerId = 99, Status = BookingStatus.Pending };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(booking);

            Assert.ThrowsAsync<UnauthorizedException>(() => _service.CancelBookingAsync(1, customerId: 5));
        }

        [Test]
        public void CancelBooking_CompletedBooking_ThrowsBusinessRuleException()
        {
            var booking = new Booking { BookingId = 2, CustomerId = 5, Status = BookingStatus.Completed };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(booking);

            Assert.ThrowsAsync<BusinessRuleException>(() => _service.CancelBookingAsync(2, customerId: 5));
        }

        [Test]
        public void CancelBooking_InProgressBooking_ThrowsBusinessRuleException()
        {
            var booking = new Booking { BookingId = 3, CustomerId = 5, Status = BookingStatus.InProgress };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(booking);

            Assert.ThrowsAsync<BusinessRuleException>(() => _service.CancelBookingAsync(3, customerId: 5));
        }

        [Test]
        public async Task CancelBooking_ValidOwner_SendsCancellationEmailAndReturnsTrue()
        {
            // Covers: Notification — customer notified when they cancel
            var booking = new Booking { BookingId = 5, CustomerId = 5, Status = BookingStatus.Pending };
            _bookingRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(booking);
            _bookingRepoMock.Setup(r => r.UpdateStatusAsync(5, BookingStatus.Cancelled, null))
                .Returns(Task.CompletedTask);
            _notifMock.Setup(n => n.NotifyBookingCancelledAsync(It.IsAny<int>(), It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            var result = await _service.CancelBookingAsync(5, customerId: 5);

            Assert.That(result, Is.True);
            _notifMock.Verify(n => n.NotifyBookingCancelledAsync(5, 5), Times.Once);
        }

        // ── My Orders ─────────────────────────────────────────────────────────

        [Test]
        public async Task GetBookingsByCustomer_ReturnsAllStatuses()
        {
            // Covers: My Orders — current (Pending/Accepted/InProgress) and past (Completed/Cancelled)
            var bookings = new List<Booking>
            {
                new() { BookingId = 1, CustomerId = 5, Status = BookingStatus.Completed,  TotalPrice = 30m },
                new() { BookingId = 2, CustomerId = 5, Status = BookingStatus.Cancelled,  TotalPrice = 20m },
                new() { BookingId = 3, CustomerId = 5, Status = BookingStatus.Pending,    TotalPrice = 40m }
            };
            _bookingRepoMock.Setup(r => r.GetByCustomerIdAsync(5)).ReturnsAsync(bookings);

            var result = (await _service.GetBookingsByCustomerAsync(5)).ToList();

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.Any(b => b.Status == "Completed"), Is.True);
            Assert.That(result.Any(b => b.Status == "Cancelled"),  Is.True);
            Assert.That(result.Any(b => b.Status == "Pending"),    Is.True);
        }
    }
}
