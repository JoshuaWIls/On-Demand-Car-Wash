using GreenCarWash.DTO;
using GreenCarWash.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }
        

        /// <summary>
        /// POST /api/payments — Customer pays for a completed booking.
        /// Optionally applies a promo code for a discount.
        /// Sends confirmation email to both customer and washer.
        /// </summary>
        [HttpPost]
[Authorize(Roles = "Customer")]
public async Task<IActionResult> Pay([FromBody] PaymentRequestDto dto)
{
    var result = await _paymentService.ProcessPaymentAsync(dto);

    // 200 with the Stripe URL — frontend does window.location.href = result.stripeUrl
    return Ok(result);
}
    }
}