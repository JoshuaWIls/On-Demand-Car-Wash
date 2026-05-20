using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService    _adminService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IConfiguration  _configuration;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IAdminService    adminService,
            IJwtTokenService jwtTokenService,
            IConfiguration   configuration,
            ILogger<AdminController> logger)
        {
            _adminService    = adminService;
            _jwtTokenService = jwtTokenService;
            _configuration   = configuration;
            _logger          = logger;
        }

        // ── Auth ──────────────────────────────────────────────────────────────

        /// <summary>POST /api/admin/login — No auth required</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] AdminLoginRequestDto dto)
        {
            var adminEmail    = _configuration["AdminSettings:Email"]    ?? "";
            var adminPassword = _configuration["AdminSettings:Password"] ?? "";

            if (!dto.Email.Equals(adminEmail, StringComparison.OrdinalIgnoreCase)
                || dto.Password != adminPassword)
                throw new UnauthorizedException("Invalid admin credentials.");

            _logger.LogInformation("[ADMIN] Admin login successful");
            var token = _jwtTokenService.GenerateToken(0, "Admin");
            return Ok(new AuthResponseDto { UserId = 0, Role = "Admin", Token = token });
        }

        // ── Order Management ──────────────────────────────────────────────────

        /// <summary>GET /api/admin/orders — View all orders (all statuses)</summary>
        [HttpGet("orders")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var result = await _adminService.GetAllOrdersAsync();
            return Ok(result);
        }

        /// <summary>PUT /api/admin/bookings/{id}/assign — Assign washer to pending booking</summary>
        [HttpPut("bookings/{id}/assign")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignWasher(int id, [FromBody] AssignWasherDto dto)
        {
            await _adminService.AssignWasherAsync(id, dto);
            return Ok(new { message = $"Washer {dto.WasherId} assigned to booking {id}." });
        }

        // ── Washer Management ─────────────────────────────────────────────────

        /// <summary>GET /api/admin/washers — List all washers</summary>
        [HttpGet("washers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllWashers()
        {
            var result = await _adminService.GetAllWashersAsync();
            return Ok(result);
        }

        /// <summary>POST /api/admin/washers — Add new washer</summary>
        [HttpPost("washers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateWasher([FromBody] WasherCreateDto dto)
        {
            var result = await _adminService.CreateWasherAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>PUT /api/admin/washers/{id} — Edit washer details</summary>
        [HttpPut("washers/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateWasher(int id, [FromBody] WasherUpdateProfileDto dto)
        {
            var result = await _adminService.UpdateWasherAsync(id, dto);
            return Ok(result);
        }

        /// <summary>PATCH /api/admin/washers/{id}/toggle — Active/Inactive washer</summary>
        [HttpPatch("washers/{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleWasherStatus(int id)
        {
            var isActive = await _adminService.ToggleWasherStatusAsync(id);
            return Ok(new { washerId = id, isActive });
        }

        // ── Customer Management ───────────────────────────────────────────────

        /// <summary>GET /api/admin/customers — List all customers</summary>
        [HttpGet("customers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var result = await _adminService.GetAllCustomersAsync();
            return Ok(result);
        }

        /// <summary>PATCH /api/admin/customers/{id}/toggle — Active/Inactive customer</summary>
        [HttpPatch("customers/{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleCustomerStatus(int id)
        {
            var isActive = await _adminService.ToggleCustomerStatusAsync(id);
            return Ok(new { customerId = id, isActive });
        }

        // ── Car Management ────────────────────────────────────────────────────

        /// <summary>GET /api/admin/cars — List all cars</summary>
        [HttpGet("cars")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllCars()
        {
            var result = await _adminService.GetAllCarsAsync();
            return Ok(result);
        }

        /// <summary>PUT /api/admin/cars/{id} — Edit car details</summary>
        [HttpPut("cars/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCar(int id, [FromBody] CarAdminRequestDto dto)
        {
            var result = await _adminService.UpdateCarAsync(id, dto);
            return Ok(result);
        }

        /// <summary>PATCH /api/admin/cars/{id}/toggle — Active/Inactive car</summary>
        [HttpPatch("cars/{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleCarStatus(int id)
        {
            var isActive = await _adminService.ToggleCarStatusAsync(id);
            return Ok(new { carId = id, isActive });
        }

        // ── Package Management ────────────────────────────────────────────────

        /// <summary>GET /api/admin/packages — List all packages</summary>
        [HttpGet("packages")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPackages()
        {
            var result = await _adminService.GetPackagesAsync();
            return Ok(result);
        }

        /// <summary>POST /api/admin/packages — Add new package</summary>
        [HttpPost("packages")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreatePackage([FromBody] PackageRequestDto dto)
        {
            var result = await _adminService.CreatePackageAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>PUT /api/admin/packages/{id} — Edit package</summary>
        [HttpPut("packages/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePackage(int id, [FromBody] PackageRequestDto dto)
        {
            var result = await _adminService.UpdatePackageAsync(id, dto);
            return Ok(result);
        }

        /// <summary>PATCH /api/admin/packages/{id}/toggle — Active/Inactive package</summary>
        [HttpPatch("packages/{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TogglePackageStatus(int id)
        {
            var isActive = await _adminService.TogglePackageStatusAsync(id);
            return Ok(new { packageId = id, isActive });
        }

        // ── Add-On Management ─────────────────────────────────────────────────

        /// <summary>GET /api/admin/addons — List all add-ons</summary>
        [HttpGet("addons")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAddOns()
        {
            var result = await _adminService.GetAddOnsAsync();
            return Ok(result);
        }

        /// <summary>POST /api/admin/addons — Add new add-on</summary>
        [HttpPost("addons")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAddOn([FromBody] AddOnRequestDto dto)
        {
            var result = await _adminService.CreateAddOnAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>PUT /api/admin/addons/{id} — Edit add-on</summary>
        [HttpPut("addons/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAddOn(int id, [FromBody] AddOnRequestDto dto)
        {
            var result = await _adminService.UpdateAddOnAsync(id, dto);
            return Ok(result);
        }

        /// <summary>PATCH /api/admin/addons/{id}/toggle — Active/Inactive add-on</summary>
        [HttpPatch("addons/{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ToggleAddOnStatus(int id)
        {
            var isActive = await _adminService.ToggleAddOnStatusAsync(id);
            return Ok(new { addOnId = id, isActive });
        }

        // ── Promo Code Management ─────────────────────────────────────────────

        /// <summary>GET /api/admin/promocodes — List all promo codes</summary>
        [HttpGet("promocodes")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPromoCodes()
        {
            var result = await _adminService.GetPromoCodesAsync();
            return Ok(result);
        }

        /// <summary>POST /api/admin/promocodes — Create promo code</summary>
        [HttpPost("promocodes")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreatePromoCode([FromBody] PromoCodeRequestDto dto)
        {
            var result = await _adminService.CreatePromoCodeAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>PUT /api/admin/promocodes/{id} — Edit promo code</summary>
        [HttpPut("promocodes/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePromoCode(int id, [FromBody] PromoCodeRequestDto dto)
        {
            var result = await _adminService.UpdatePromoCodeAsync(id, dto);
            return Ok(result);
        }

        /// <summary>PATCH /api/admin/promocodes/{id}/toggle — Active/Inactive promo code</summary>
        [HttpPatch("promocodes/{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> TogglePromoCodeStatus(int id)
        {
            var isActive = await _adminService.TogglePromoCodeStatusAsync(id);
            return Ok(new { promoCodeId = id, isActive });
        }
    }

    public class AdminLoginRequestDto
    {
        public string Email    { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
