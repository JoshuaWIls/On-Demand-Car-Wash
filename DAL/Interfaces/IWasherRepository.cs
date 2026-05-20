using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface IWasherRepository
    {
        Task<Washer?> GetByIdAsync(int id);
        Task<Washer?> GetByEmailAsync(string email);
        Task<IEnumerable<Washer>> GetAllAsync();
        Task<IEnumerable<Washer>> GetAvailableWashersAsync();
        Task<Washer> CreateAsync(Washer washer);
        Task<Washer> UpdateAsync(Washer washer);
        Task<bool> EmailExistsAsync(string email);
    }
}