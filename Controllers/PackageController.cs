using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    /// <summary>
    /// Public read-only endpoints for browsing service packages and add-ons.
    /// No authentication required — customers must be able to see what is available
    /// before they register or log in.
    /// </summary>
    [ApiController]
    [Route("api/packages")]
    [AllowAnonymous]
    public class PackageController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public PackageController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// GET /api/packages
        /// Returns all active service packages with name, description and price.
        /// Used by customers to select a package when creating a booking.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPackages()
        {
            var result = await _adminService.GetPackagesAsync();
            return Ok(result);
        }
    }
}
