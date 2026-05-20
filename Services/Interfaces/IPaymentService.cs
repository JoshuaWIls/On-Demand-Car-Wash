using GreenCarWash.DTO;

namespace GreenCarWash.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto dto);
    }
}