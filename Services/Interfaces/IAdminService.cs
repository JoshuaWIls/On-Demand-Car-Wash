using GreenCarWash.DTO;

namespace GreenCarWash.Services.Interfaces
{
    public interface IAdminService
    {
        Task<IEnumerable<BookingResponseDto>>      GetAllOrdersAsync();
        Task                                       AssignWasherAsync(int bookingId, AssignWasherDto dto);
        Task<IEnumerable<WasherProfileResponseDto>> GetAllWashersAsync();
        Task<WasherProfileResponseDto>             CreateWasherAsync(WasherCreateDto dto);
        Task<WasherProfileResponseDto>             UpdateWasherAsync(int washerId, WasherUpdateProfileDto dto);
        Task<bool>                                 ToggleWasherStatusAsync(int washerId);
        Task<IEnumerable<CustomerResponseDto>>     GetAllCustomersAsync();
        Task<bool>                                 ToggleCustomerStatusAsync(int customerId);
        Task<IEnumerable<CarAdminResponseDto>>     GetAllCarsAsync();
        Task<CarAdminResponseDto>                  UpdateCarAsync(int carId, CarAdminRequestDto dto);
        Task<bool>                                 ToggleCarStatusAsync(int carId);
        Task<IEnumerable<PackageResponseDto>>      GetPackagesAsync();
        Task<PackageResponseDto>                   CreatePackageAsync(PackageRequestDto dto);
        Task<PackageResponseDto>                   UpdatePackageAsync(int packageId, PackageRequestDto dto);
        Task<bool>                                 TogglePackageStatusAsync(int packageId);
        Task<IEnumerable<AddOnResponseDto>>        GetAddOnsAsync();
        Task<AddOnResponseDto>                     CreateAddOnAsync(AddOnRequestDto dto);
        Task<AddOnResponseDto>                     UpdateAddOnAsync(int addOnId, AddOnRequestDto dto);
        Task<bool>                                 ToggleAddOnStatusAsync(int addOnId);
        Task<IEnumerable<PromoCodeResponseDto>>    GetPromoCodesAsync();
        Task<PromoCodeResponseDto>                 CreatePromoCodeAsync(PromoCodeRequestDto dto);
        Task<PromoCodeResponseDto>                 UpdatePromoCodeAsync(int promoCodeId, PromoCodeRequestDto dto);
        Task<bool>                                 TogglePromoCodeStatusAsync(int promoCodeId);
    }
}