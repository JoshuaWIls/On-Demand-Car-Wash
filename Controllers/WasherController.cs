using GreenCarWash.DTO;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    [ApiController]
    [Route("api/washers")]
    public class WasherController : ControllerBase
    {
        private readonly IWasherService _washerService;

        public WasherController(IWasherService washerService)
        {
            _washerService = washerService;
        }

        /// <summary>POST /api/washers/login — public</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] WasherLoginRequestDto dto)
        {
            var result = await _washerService.LoginAsync(dto);
            return Ok(result);
        }

        /// <summary>PUT /api/washers/bookings/{id}/respond — Accept or Decline a booking</summary>
        [HttpPut("bookings/{id:int}/respond")]
        [Authorize(Roles = "Washer")]
        public async Task<IActionResult> RespondToBooking(int id, [FromQuery] int washerId, [FromBody] WasherRespondDto dto)
        {
            await _washerService.RespondToBookingAsync(id, washerId, dto);
            return Ok(new { bookingId = id, action = dto.Action, message = $"Booking successfully {dto.Action}ed." });
        }

        /// <summary>PUT /api/washers/bookings/{id}/complete — Mark wash as complete, include photo URL</summary>
        [HttpPut("bookings/{id:int}/complete")]
        [Authorize(Roles = "Washer")]
        public async Task<IActionResult> CompleteWash(int id, [FromQuery] int washerId, [FromBody] WasherCompleteDto dto)
        {
            await _washerService.CompleteWashAsync(id, washerId, dto);
            return Ok(new { bookingId = id, status = "Completed", message = "Wash marked as complete. Invoice sent to customer." });
        }

        /// <summary>GET /api/washers/{id}/bookings — View all bookings (current + past orders)</summary>
        [HttpGet("{id:int}/bookings")]
        [Authorize(Roles = "Washer,Admin")]
        public async Task<IActionResult> GetBookings(int id)
        {
            var result = await _washerService.GetWasherBookingsAsync(id);
            return Ok(result);
        }

        /// <summary>GET /api/washers/{id}/profile — View washer profile and ratings</summary>
        [HttpGet("{id:int}/profile")]
        [Authorize(Roles = "Washer,Admin,Customer")]
        public async Task<IActionResult> GetProfile(int id)
        {
            var result = await _washerService.GetProfileAsync(id);
            return Ok(result);
        }

        /// <summary>PUT /api/washers/{id}/profile — Update profile picture and contact info</summary>
        [HttpPut("{id:int}/profile")]
        [Authorize(Roles = "Washer")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] WasherUpdateProfileDto dto)
        {
            var result = await _washerService.UpdateProfileAsync(id, dto);
            return Ok(result);
        }
    }
}
