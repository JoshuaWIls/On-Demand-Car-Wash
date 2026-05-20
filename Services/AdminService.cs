using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Business logic for all admin operations.
    /// Covers: orders, washer/customer/car/package/add-on/promo-code management.
    /// </summary>
    public class AdminService : IAdminService
    {
        private readonly IBookingRepository      _bookingRepository;
        private readonly IPackageRepository      _packageRepository;
        private readonly IAddOnRepository        _addOnRepository;
        private readonly IWasherRepository       _washerRepository;
        private readonly ICustomerRepository     _customerRepository;
        private readonly ICarRepository          _carRepository;
        private readonly IPromoCodeRepository    _promoCodeRepository;
        private readonly IPasswordHasher<object> _passwordHasher;
        private readonly ILogger<AdminService>   _logger;

        public AdminService(
            IBookingRepository      bookingRepository,
            IPackageRepository      packageRepository,
            IAddOnRepository        addOnRepository,
            IWasherRepository       washerRepository,
            ICustomerRepository     customerRepository,
            ICarRepository          carRepository,
            IPromoCodeRepository    promoCodeRepository,
            IPasswordHasher<object> passwordHasher,
            ILogger<AdminService>   logger)
        {
            _bookingRepository   = bookingRepository;
            _packageRepository   = packageRepository;
            _addOnRepository     = addOnRepository;
            _washerRepository    = washerRepository;
            _customerRepository  = customerRepository;
            _carRepository       = carRepository;
            _promoCodeRepository = promoCodeRepository;
            _passwordHasher      = passwordHasher;
            _logger              = logger;
        }

        // ── Orders ────────────────────────────────────────────────────────────

        public async Task<IEnumerable<BookingResponseDto>> GetAllOrdersAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            return bookings.Select(b => new BookingResponseDto
            {
                BookingId     = b.BookingId,
                Status        = b.Status.ToString(),
                TotalPrice    = b.TotalPrice,
                ScheduledDate = b.ScheduledDate,
                WasherName    = b.Washer?.Name
            });
        }

        public async Task AssignWasherAsync(int bookingId, AssignWasherDto dto)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId)
                ?? throw new NotFoundException($"Booking with id {bookingId} was not found.");

            var washer = await _washerRepository.GetByIdAsync(dto.WasherId)
                ?? throw new NotFoundException($"Washer with id {dto.WasherId} was not found.");

            if (!washer.IsActive)
                throw new BusinessRuleException("Cannot assign an inactive washer to a booking.");

            await _bookingRepository.UpdateStatusAsync(bookingId, BookingStatus.Accepted, dto.WasherId);
            _logger.LogInformation("[ADMIN] Washer {WasherId} assigned to Booking {BookingId}", dto.WasherId, bookingId);
        }

        // ── Washer Management ─────────────────────────────────────────────────

        public async Task<IEnumerable<WasherProfileResponseDto>> GetAllWashersAsync()
        {
            var washers = await _washerRepository.GetAllAsync();
            return washers.Select(MapToWasherDto);
        }

        public async Task<WasherProfileResponseDto> CreateWasherAsync(WasherCreateDto dto)
        {
            if (await _washerRepository.EmailExistsAsync(dto.Email))
                throw new ConflictException($"A washer with email {dto.Email} already exists.");

            var washer = new Washer
            {
                Name         = dto.Name,
                Email        = dto.Email,
                Phone        = dto.Phone,
                PasswordHash = _passwordHasher.HashPassword(null!, dto.Password),
                IsActive     = true
            };

            var created = await _washerRepository.CreateAsync(washer);
            _logger.LogInformation("[ADMIN] Washer created with WasherId={WasherId}", created.WasherId);
            return MapToWasherDto(created);
        }

        public async Task<WasherProfileResponseDto> UpdateWasherAsync(int washerId, WasherUpdateProfileDto dto)
        {
            var existing = await _washerRepository.GetByIdAsync(washerId)
                ?? throw new NotFoundException($"Washer with id {washerId} was not found.");

            var updated = new Washer
            {
                WasherId          = existing.WasherId,
                Name              = dto.Name,
                Email             = existing.Email,
                Phone             = dto.Phone,
                ProfilePictureUrl = dto.ProfilePictureUrl ?? existing.ProfilePictureUrl,
                PasswordHash      = existing.PasswordHash,
                AverageRating     = existing.AverageRating,
                IsActive          = existing.IsActive
            };

            var saved = await _washerRepository.UpdateAsync(updated);
            _logger.LogInformation("[ADMIN] Washer {WasherId} updated", washerId);
            return MapToWasherDto(saved);
        }

        public async Task<bool> ToggleWasherStatusAsync(int washerId)
        {
            var washer = await _washerRepository.GetByIdAsync(washerId)
                ?? throw new NotFoundException($"Washer with id {washerId} was not found.");

            washer = new Washer
            {
                WasherId          = washer.WasherId,
                Name              = washer.Name,
                Email             = washer.Email,
                Phone             = washer.Phone,
                ProfilePictureUrl = washer.ProfilePictureUrl,
                PasswordHash      = washer.PasswordHash,
                AverageRating     = washer.AverageRating,
                IsActive          = !washer.IsActive
            };

            await _washerRepository.UpdateAsync(washer);
            _logger.LogInformation("[ADMIN] Washer {WasherId} IsActive toggled to {Status}", washerId, washer.IsActive);
            return washer.IsActive;
        }

        // ── Customer Management ───────────────────────────────────────────────

        public async Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return customers.Select(c => new CustomerResponseDto
            {
                CustomerId = c.CustomerId,
                FirstName  = c.FirstName,
                LastName   = c.LastName,
                Email      = c.Email,
                Phone      = c.Phone
            });
        }

        public async Task<bool> ToggleCustomerStatusAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new NotFoundException($"Customer with id {customerId} was not found.");

            customer = new Customer
            {
                CustomerId   = customer.CustomerId,
                FirstName    = customer.FirstName,
                LastName     = customer.LastName,
                Email        = customer.Email,
                Phone        = customer.Phone,
                PasswordHash = customer.PasswordHash,
                IsActive     = !customer.IsActive
            };

            await _customerRepository.UpdateAsync(customer);
            _logger.LogInformation("[ADMIN] Customer {CustomerId} IsActive toggled to {Status}", customerId, customer.IsActive);
            return customer.IsActive;
        }

        // ── Car Management ────────────────────────────────────────────────────

        public async Task<IEnumerable<CarAdminResponseDto>> GetAllCarsAsync()
        {
            var cars = await _carRepository.GetAllAsync();
            return cars.Select(MapToCarDto);
        }

        public async Task<CarAdminResponseDto> UpdateCarAsync(int carId, CarAdminRequestDto dto)
        {
            var car = await _carRepository.GetCarByIdAsync(carId)
                ?? throw new NotFoundException($"Car with id {carId} was not found.");

            var updated = new Car
            {
                CarId      = car.CarId,
                CustomerId = car.CustomerId,
                Make       = dto.Make,
                Model      = dto.Model,
                Year       = dto.Year,
                ImageUrl   = dto.ImageUrl ?? car.ImageUrl,
                IsActive   = car.IsActive
            };

            var saved = await _carRepository.UpdateAsync(updated);
            _logger.LogInformation("[ADMIN] Car {CarId} updated", carId);
            return MapToCarDto(saved);
        }

        public async Task<bool> ToggleCarStatusAsync(int carId)
        {
            var car = await _carRepository.GetCarByIdAsync(carId)
                ?? throw new NotFoundException($"Car with id {carId} was not found.");

            var updated = new Car
            {
                CarId      = car.CarId,
                CustomerId = car.CustomerId,
                Make       = car.Make,
                Model      = car.Model,
                Year       = car.Year,
                ImageUrl   = car.ImageUrl,
                IsActive   = !car.IsActive
            };

            await _carRepository.UpdateAsync(updated);
            _logger.LogInformation("[ADMIN] Car {CarId} IsActive toggled to {Status}", carId, updated.IsActive);
            return updated.IsActive;
        }

        // ── Package Management ────────────────────────────────────────────────

        public async Task<IEnumerable<PackageResponseDto>> GetPackagesAsync()
        {
            var packages = await _packageRepository.GetAllAsync();
            return packages.Select(MapToPackageDto);
        }

        public async Task<PackageResponseDto> CreatePackageAsync(PackageRequestDto dto)
        {
            var package = new ServicePackage
            {
                Name        = dto.Name,
                Description = dto.Description,
                Price       = dto.Price,
                IsActive    = true
            };
            var created = await _packageRepository.CreateAsync(package);
            _logger.LogInformation("[ADMIN] Package created with PackageId={PackageId}", created.PackageId);
            return MapToPackageDto(created);
        }

        public async Task<PackageResponseDto> UpdatePackageAsync(int packageId, PackageRequestDto dto)
        {
            var existing = await _packageRepository.GetPackageByIdAsync(packageId)
                ?? throw new NotFoundException($"Package with id {packageId} was not found.");

            existing.Name        = dto.Name;
            existing.Description = dto.Description;
            existing.Price       = dto.Price;

            var saved = await _packageRepository.UpdateAsync(existing);
            _logger.LogInformation("[ADMIN] Package {PackageId} updated", packageId);
            return MapToPackageDto(saved);
        }

        public async Task<bool> TogglePackageStatusAsync(int packageId)
        {
            var existing = await _packageRepository.GetPackageByIdAsync(packageId)
                ?? throw new NotFoundException($"Package with id {packageId} was not found.");

            existing.IsActive = !existing.IsActive;
            await _packageRepository.UpdateAsync(existing);
            _logger.LogInformation("[ADMIN] Package {PackageId} IsActive toggled to {Status}", packageId, existing.IsActive);
            return existing.IsActive;
        }

        // ── Add-On Management ─────────────────────────────────────────────────

        public async Task<IEnumerable<AddOnResponseDto>> GetAddOnsAsync()
        {
            var addOns = await _addOnRepository.GetAllAsync();
            return addOns.Select(MapToAddOnDto);
        }

        public async Task<AddOnResponseDto> CreateAddOnAsync(AddOnRequestDto dto)
        {
            var addOn = new AddOn { Name = dto.Name, Price = dto.Price, IsActive = true };
            var created = await _addOnRepository.CreateAsync(addOn);
            _logger.LogInformation("[ADMIN] AddOn created with AddOnId={AddOnId}", created.AddOnId);
            return MapToAddOnDto(created);
        }

        public async Task<AddOnResponseDto> UpdateAddOnAsync(int addOnId, AddOnRequestDto dto)
        {
            var existing = await _addOnRepository.GetAddOnByIdAsync(addOnId)
                ?? throw new NotFoundException($"AddOn with id {addOnId} was not found.");

            existing.Name  = dto.Name;
            existing.Price = dto.Price;

            var saved = await _addOnRepository.UpdateAsync(existing);
            _logger.LogInformation("[ADMIN] AddOn {AddOnId} updated", addOnId);
            return MapToAddOnDto(saved);
        }

        public async Task<bool> ToggleAddOnStatusAsync(int addOnId)
        {
            var existing = await _addOnRepository.GetAddOnByIdAsync(addOnId)
                ?? throw new NotFoundException($"AddOn with id {addOnId} was not found.");

            existing.IsActive = !existing.IsActive;
            await _addOnRepository.UpdateAsync(existing);
            _logger.LogInformation("[ADMIN] AddOn {AddOnId} IsActive toggled to {Status}", addOnId, existing.IsActive);
            return existing.IsActive;
        }

        // ── Promo Code Management ─────────────────────────────────────────────

        public async Task<IEnumerable<PromoCodeResponseDto>> GetPromoCodesAsync()
        {
            var codes = await _promoCodeRepository.GetAllAsync();
            return codes.Select(MapToPromoDto);
        }

        public async Task<PromoCodeResponseDto> CreatePromoCodeAsync(PromoCodeRequestDto dto)
        {
            var promo = new PromoCode
            {
                Code            = dto.Code.ToUpperInvariant(),
                DiscountPercent = dto.DiscountPercent,
                ExpiryDate      = dto.ExpiryDate,
                IsActive        = true
            };
            var created = await _promoCodeRepository.CreateAsync(promo);
            _logger.LogInformation("[ADMIN] PromoCode '{Code}' created", created.Code);
            return MapToPromoDto(created);
        }

        public async Task<PromoCodeResponseDto> UpdatePromoCodeAsync(int promoCodeId, PromoCodeRequestDto dto)
        {
            var existing = await _promoCodeRepository.GetByIdAsync(promoCodeId)
                ?? throw new NotFoundException($"PromoCode with id {promoCodeId} was not found.");

            existing.Code            = dto.Code.ToUpperInvariant();
            existing.DiscountPercent = dto.DiscountPercent;
            existing.ExpiryDate      = dto.ExpiryDate;

            var saved = await _promoCodeRepository.UpdateAsync(existing);
            _logger.LogInformation("[ADMIN] PromoCode {PromoCodeId} updated", promoCodeId);
            return MapToPromoDto(saved);
        }

        public async Task<bool> TogglePromoCodeStatusAsync(int promoCodeId)
        {
            var existing = await _promoCodeRepository.GetByIdAsync(promoCodeId)
                ?? throw new NotFoundException($"PromoCode with id {promoCodeId} was not found.");

            existing.IsActive = !existing.IsActive;
            await _promoCodeRepository.UpdateAsync(existing);
            _logger.LogInformation("[ADMIN] PromoCode {PromoCodeId} IsActive toggled to {Status}", promoCodeId, existing.IsActive);
            return existing.IsActive;
        }

        // ── Private Mappers ───────────────────────────────────────────────────

        private static WasherProfileResponseDto MapToWasherDto(Washer w) => new()
        {
            WasherId          = w.WasherId,
            Name              = w.Name,
            Email             = w.Email,
            Phone             = w.Phone,
            ProfilePictureUrl = w.ProfilePictureUrl,
            AverageRating     = w.AverageRating,
            IsActive          = w.IsActive
        };

        private static CarAdminResponseDto MapToCarDto(Car c) => new()
        {
            CarId      = c.CarId,
            CustomerId = c.CustomerId,
            Make       = c.Make,
            Model      = c.Model,
            Year       = c.Year,
            ImageUrl   = c.ImageUrl,
            IsActive   = c.IsActive
        };

        private static PackageResponseDto MapToPackageDto(ServicePackage p) => new()
        {
            PackageId   = p.PackageId,
            Name        = p.Name,
            Description = p.Description,
            Price       = p.Price,
            IsActive    = p.IsActive
        };

        private static AddOnResponseDto MapToAddOnDto(AddOn a) => new()
        {
            AddOnId  = a.AddOnId,
            Name     = a.Name,
            Price    = a.Price,
            IsActive = a.IsActive
        };

        private static PromoCodeResponseDto MapToPromoDto(PromoCode p) => new()
        {
            PromoCodeId     = p.PromoCodeId,
            Code            = p.Code,
            DiscountPercent = p.DiscountPercent,
            ExpiryDate      = p.ExpiryDate,
            IsActive        = p.IsActive
        };
    }
}
