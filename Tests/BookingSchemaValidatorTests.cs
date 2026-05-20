using GreenCarWash.DTO;
using GreenCarWash.Validators;
using NUnit.Framework;

namespace GreenCarWash.Tests
{
    [TestFixture]
    public class BookingSchemaValidatorTests
    {
        private BookingSchemaValidator _validator = null!;

        [SetUp]
        public void SetUp() => _validator = new BookingSchemaValidator();

        // ── Valid ─────────────────────────────────────────────────────────────

        [Test]
        public void Validate_ValidDto_ReturnsTrue()
        {
            var dto    = new BookingRequestDto { CustomerId = 5, CarId = 3, PackageId = 2, Location = "42 Oak Street" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.True);
            Assert.That(result.Errors, Is.Empty);
        }

        // ── Location ──────────────────────────────────────────────────────────
        [Test]
        public void Validate_MissingLocation_ReturnsFalse()
        {
            
            var dto    = new BookingRequestDto { CustomerId = 1, CarId = 1, PackageId = 1, Location = "" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("Location is required."));
        }

        [Test]
        public void Validate_WhitespaceLocation_ReturnsFalse()
        {
            var dto    = new BookingRequestDto { CustomerId = 1, CarId = 1, PackageId = 1, Location = "   " };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("Location is required."));
        }

        // ── Package ───────────────────────────────────────────────────────────

        [Test]
        public void Validate_InvalidPackageId_ReturnsFalse()
        {
            // Covers: Service Plan Management — invalid package ID rejected
            var dto    = new BookingRequestDto { CustomerId = 1, CarId = 1, PackageId = 0, Location = "Test" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("PackageId must reference an active service package."));
        }

        [Test]
        public void Validate_NegativePackageId_ReturnsFalse()
        {
            var dto    = new BookingRequestDto { CustomerId = 1, CarId = 1, PackageId = -5, Location = "Test" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("PackageId must reference an active service package."));
        }

        // ── Car ───────────────────────────────────────────────────────────────

        [Test]
        public void Validate_InvalidCarId_ReturnsFalse()
        {
            // Covers: Car Management — invalid car ID rejected
            var dto    = new BookingRequestDto { CustomerId = 1, CarId = -1, PackageId = 2, Location = "Test" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("CarId is required and must be a valid positive integer."));
        }

        [Test]
        public void Validate_ZeroCarId_ReturnsFalse()
        {
            var dto    = new BookingRequestDto { CustomerId = 1, CarId = 0, PackageId = 2, Location = "Test" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors, Has.Some.Contains("CarId is required and must be a valid positive integer."));
        }

        // ── Customer ──────────────────────────────────────────────────────────

        [Test]
        public void Validate_InvalidCustomerId_ReturnsFalse()
        {
            // Covers: User Management — zero customer ID is invalid
            var dto    = new BookingRequestDto { CustomerId = 0, CarId = 1, PackageId = 2, Location = "Test" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
        }

        // ── Multiple Errors ───────────────────────────────────────────────────

        [Test]
        public void Validate_MultipleInvalidFields_ReturnsAllErrors()
        {
            // Covers: Validation best practice — all errors reported at once
            var dto    = new BookingRequestDto { CustomerId = 0, CarId = -1, PackageId = 0, Location = "" };
            var result = _validator.Validate(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors.Count(), Is.GreaterThanOrEqualTo(3));
        }
    }
}
