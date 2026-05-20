using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    /// <summary>
    /// Public read-only endpoint for browsing available add-ons.
    /// No authentication required — customers browse add-ons when building their booking.
    /// </summary>
    [ApiController]
    [Route("api/addons")]
    [AllowAnonymous]
    public class AddOnController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AddOnController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        /// <summary>
        /// GET /api/addons
        /// Returns all available add-ons with name, description and price.
        /// Used by customers to optionally add extras to their booking.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAddOns()
        {
            var result = await _adminService.GetAddOnsAsync();
            return Ok(result);
        }
    }
}
