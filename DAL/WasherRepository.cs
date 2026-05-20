using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    public class WasherRepository : IWasherRepository
    {
        private readonly ApplicationContext _context;

        public WasherRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Washer?> GetByIdAsync(int id)
            => await _context.T_WASHERS.AsNoTracking()
                .FirstOrDefaultAsync(w => w.WasherId == id);

        public async Task<Washer?> GetByEmailAsync(string email)
            => await _context.T_WASHERS.AsNoTracking()
                .FirstOrDefaultAsync(w => w.Email == email);

        public async Task<IEnumerable<Washer>> GetAllAsync()
            => await _context.T_WASHERS.AsNoTracking()
                .OrderBy(w => w.Name).ToListAsync();

        public async Task<IEnumerable<Washer>> GetAvailableWashersAsync()
            => await _context.T_WASHERS.AsNoTracking()
                .Where(w => w.IsActive).ToListAsync();

        public async Task<Washer> CreateAsync(Washer washer)
        {
            await _context.T_WASHERS.AddAsync(washer);
            await _context.SaveChangesAsync();
            return washer;
        }

        public async Task<Washer> UpdateAsync(Washer washer)
        {
            _context.T_WASHERS.Update(washer);
            await _context.SaveChangesAsync();
            return washer;
        }

        public async Task<bool> EmailExistsAsync(string email)
            => await _context.T_WASHERS.AnyAsync(w => w.Email == email);
    }
}