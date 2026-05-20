using GreenCarWash.DTO;
using GreenCarWash.Exceptions;
using GreenCarWash.Services.Interfaces;
using GreenCarWash.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GreenCarWash.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly CustomerSchemaValidator _validator;

        // Constructor Injection
        public CustomerController(ICustomerService customerService, CustomerSchemaValidator validator)
        {
            _customerService = customerService;
            _validator       = validator;
        }

        /// <summary>POST /api/customers/register — public</summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] CustomerRegisterRequestDto dto)
        {
            var validation = _validator.Validate(dto);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var result = await _customerService.RegisterCustomerAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.CustomerId }, result);
        }

        /// <summary>POST /api/customers/login — public</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] CustomerLoginRequestDto dto)
        {
            var result = await _customerService.LoginAsync(dto);
            return Ok(result);
        }

        /// <summary>GET /api/customers/{id} — requires Customer JWT</summary>
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _customerService.GetCustomerAsync(id);
            return Ok(result);
        }

        /// <summary>PUT /api/customers/{id} — requires Customer JWT</summary>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateRequestDto dto)
        {
            var result = await _customerService.UpdateProfileAsync(id, dto);
            return Ok(result);
        }

        /// <summary>POST /api/customers/{id}/cars — requires Customer JWT</summary>
        [HttpPost("{id:int}/cars")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> AddCar(int id, [FromBody] CarRequestDto dto)
        {
            var result = await _customerService.AddCarAsync(id, dto);
            return StatusCode(201, result);
        }

        /// <summary>GET /api/customers/{id}/cars — requires Customer JWT</summary>
        [HttpGet("{id:int}/cars")]
        [Authorize(Roles = "Customer,Admin")]
        public async Task<IActionResult> GetCars(int id)
        {
            var result = await _customerService.GetCarsAsync(id);
            return Ok(result);
        }
    }
}
