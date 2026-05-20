using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    [Authorize]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly ReviewSchemaValidator _validator;

        // Constructor Injection
        public ReviewController(IReviewService reviewService, ReviewSchemaValidator validator)
        {
            _reviewService = reviewService;
            _validator     = validator;
        }

        /// <summary>POST /api/reviews</summary>
        [HttpPost]
        public async Task<IActionResult> SubmitReview([FromBody] ReviewRequestDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var result = await _reviewService.SubmitReviewAsync(dto);
            return StatusCode(201, result);
        }

        /// <summary>GET /api/reviews/washer/{washerId}</summary>
        [HttpGet("washer/{washerId:int}")]
        public async Task<IActionResult> GetWasherReviews(int washerId)
        {
            var result = await _reviewService.GetReviewsByWasherAsync(washerId);
            return Ok(result);
        }
    }
}
