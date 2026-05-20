using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface IAddOnRepository
    {
        Task<AddOn?> GetAddOnByIdAsync(int id);
        Task<IEnumerable<AddOn>> GetAllActiveAddOnsAsync();
        Task<IEnumerable<AddOn>> GetAllAsync();
        Task<IEnumerable<AddOn>> GetAddOnsByIdsAsync(IEnumerable<int> ids);
        Task<AddOn> CreateAsync(AddOn addOn);
        Task<AddOn> UpdateAsync(AddOn addOn);
    }
}