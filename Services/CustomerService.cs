using GreenCarWash.DAL.Interfaces;
using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Models;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Business logic for customer registration, login, profile, and car management.
    /// All DAL dependencies injected via constructor.
    /// </summary>
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository     _customerRepository;
        private readonly ICarRepository          _carRepository;
        private readonly IJwtTokenService        _jwtTokenService;
        private readonly IEmailService           _emailService;
        private readonly IPasswordHasher<object> _passwordHasher;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(
            ICustomerRepository      customerRepository,
            ICarRepository           carRepository,
            IJwtTokenService         jwtTokenService,
            IEmailService            emailService,
            IPasswordHasher<object>  passwordHasher,
            ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository;
            _carRepository      = carRepository;
            _jwtTokenService    = jwtTokenService;
            _emailService       = emailService;
            _passwordHasher     = passwordHasher;
            _logger             = logger;
        }

        public async Task<CustomerResponseDto> RegisterCustomerAsync(CustomerRegisterRequestDto dto)
        {
            if (await _customerRepository.EmailExistsAsync(dto.Email))
                throw new ConflictException("A customer with this email already exists.");

            var customer = new Customer
            {
                FirstName    = dto.FirstName,
                LastName     = dto.LastName,
                Email        = dto.Email,
                Phone        = dto.Phone,
                PasswordHash = _passwordHasher.HashPassword(null!, dto.Password)
            };

            var created = await _customerRepository.CreateCustomerAsync(customer);

            _logger.LogInformation("[CUSTOMER] Registered CustomerId={CustomerId}", created.CustomerId);

            // Send welcome email — failure is caught inside EmailService, never throws
            await _emailService.SendWelcomeEmailAsync(created.Email, created.FirstName);

            return MapToResponse(created);
        }

        public async Task<AuthResponseDto> LoginAsync(CustomerLoginRequestDto dto)
        {
            var customer = await _customerRepository.GetByEmailAsync(dto.Email)
                ?? throw new UnauthorizedException("Invalid email or password.");

            if (!customer.IsActive)
                throw new UnauthorizedException("Your account has been deactivated. Please contact support.");

            var result = _passwordHasher.VerifyHashedPassword(null!, customer.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
                throw new UnauthorizedException("Invalid email or password.");

            _logger.LogInformation("[CUSTOMER] Login successful for CustomerId={CustomerId}", customer.CustomerId);

            var token = _jwtTokenService.GenerateToken(customer.CustomerId, "Customer");
            return new AuthResponseDto { UserId = customer.CustomerId, Role = "Customer", Token = token };
        }

        public async Task<CustomerResponseDto> GetCustomerAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Customer with id {id} was not found.");
            return MapToResponse(customer);
        }

        public async Task<CustomerResponseDto> UpdateProfileAsync(int id, CustomerUpdateRequestDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Customer with id {id} was not found.");

            customer.FirstName = dto.FirstName;
            customer.LastName  = dto.LastName;
            customer.Phone     = dto.Phone;

            var updated = await _customerRepository.UpdateAsync(customer);
            _logger.LogInformation("[CUSTOMER] Profile updated for CustomerId={CustomerId}", id);
            return MapToResponse(updated);
        }

        public async Task<CarResponseDto> AddCarAsync(int customerId, CarRequestDto dto)
        {
            _ = await _customerRepository.GetByIdAsync(customerId)
                ?? throw new NotFoundException($"Customer with id {customerId} was not found.");

            var car = new Car
            {
                CustomerId = customerId,
                Make       = dto.Make,
                Model      = dto.Model,
                Year       = dto.Year,
                ImageUrl   = dto.ImageUrl
            };

            var created = await _carRepository.AddCarAsync(car);
            _logger.LogInformation("[CUSTOMER] Car added CarId={CarId} for CustomerId={CustomerId}", created.CarId, customerId);
            return MapCarToResponse(created);
        }

        public async Task<IEnumerable<CarResponseDto>> GetCarsAsync(int customerId)
        {
            var cars = await _carRepository.GetCarsByCustomerIdAsync(customerId);
            return cars.Select(MapCarToResponse);
        }

        // ── Private Mapping Helpers ───────────────────────────────────────────

        private static CustomerResponseDto MapToResponse(Customer c) => new()
        {
            CustomerId = c.CustomerId,
            FirstName  = c.FirstName,
            LastName   = c.LastName,
            Email      = c.Email,
            Phone      = c.Phone
        };

        private static CarResponseDto MapCarToResponse(Car c) => new()
        {
            CarId    = c.CarId,
            Make     = c.Make,
            Model    = c.Model,
            Year     = c.Year,
            ImageUrl = c.ImageUrl
        };
    }
}
