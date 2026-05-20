using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<bool> EmailExistsAsync(string email);
        Task<Customer> UpdateAsync(Customer customer);
        Task<IEnumerable<Customer>> GetAllAsync();
    }
}