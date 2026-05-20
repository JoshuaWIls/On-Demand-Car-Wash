using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize]  // all booking endpoints require a valid JWT
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly BookingSchemaValidator _validator;

        // Constructor Injection
        public BookingController(IBookingService bookingService, BookingSchemaValidator validator)
        {
            _bookingService = bookingService;
            _validator      = validator;
        }

        /// <summary>POST /api/bookings — Wash Now</summary>
        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequestDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var result = await _bookingService.CreateBookingAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>POST /api/bookings/schedule — Schedule Later</summary>
        [HttpPost("schedule")]
        public async Task<IActionResult> ScheduleBooking([FromBody] ScheduleBookingRequestDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var result = await _bookingService.ScheduleBookingAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>GET /api/bookings/{id}</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetBooking(int id)
        {
            var result = await _bookingService.GetBookingAsync(id);
            return Ok(result);
        }

        /// <summary>PUT /api/bookings/{id}/cancel</summary>
        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> CancelBooking(int id, [FromQuery] int customerId)
        {
            await _bookingService.CancelBookingAsync(id, customerId);
            return Ok(new { message = "Booking cancelled successfully." });
        }

        /// <summary>GET /api/customers/{customerId}/bookings</summary>
        [HttpGet("~/api/customers/{customerId:int}/bookings")]
        public async Task<IActionResult> GetMyBookings(int customerId)
        {
            var result = await _bookingService.GetBookingsByCustomerAsync(customerId);
            return Ok(result);
        }
    }
}