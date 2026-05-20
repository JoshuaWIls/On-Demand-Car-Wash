using GreenCarWash.DTO;

namespace GreenCarWash.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto> RegisterCustomerAsync(CustomerRegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(CustomerLoginRequestDto dto);
        Task<CustomerResponseDto> GetCustomerAsync(int id);
        Task<CustomerResponseDto> UpdateProfileAsync(int id, CustomerUpdateRequestDto dto);
        Task<CarResponseDto> AddCarAsync(int customerId, CarRequestDto dto);
        Task<IEnumerable<CarResponseDto>> GetCarsAsync(int customerId);
    }
}
