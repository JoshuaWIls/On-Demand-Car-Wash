using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationContext _context;

        public CustomerRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            await _context.T_CUSTOMERS.AddAsync(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer?> GetByIdAsync(int id)
            => await _context.T_CUSTOMERS.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);

        public async Task<Customer?> GetByEmailAsync(string email)
            => await _context.T_CUSTOMERS.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Email == email);

        public async Task<bool> EmailExistsAsync(string email)
            => await _context.T_CUSTOMERS.AnyAsync(c => c.Email == email);

        public async Task<Customer> UpdateAsync(Customer customer)
        {
            _context.T_CUSTOMERS.Update(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
            => await _context.T_CUSTOMERS.AsNoTracking()
                .OrderBy(c => c.LastName).ToListAsync();
    }
}