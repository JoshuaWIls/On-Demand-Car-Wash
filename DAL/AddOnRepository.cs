using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    public class AddOnRepository : IAddOnRepository
    {
        private readonly ApplicationContext _context;

        public AddOnRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<AddOn?> GetAddOnByIdAsync(int id)
            => await _context.T_ADDONS.AsNoTracking()
                .FirstOrDefaultAsync(a => a.AddOnId == id);

        public async Task<IEnumerable<AddOn>> GetAllActiveAddOnsAsync()
            => await _context.T_ADDONS.AsNoTracking()
                .Where(a => a.IsActive).ToListAsync();

        public async Task<IEnumerable<AddOn>> GetAllAsync()
            => await _context.T_ADDONS.AsNoTracking()
                .OrderBy(a => a.AddOnId).ToListAsync();

        public async Task<IEnumerable<AddOn>> GetAddOnsByIdsAsync(IEnumerable<int> ids)
            => await _context.T_ADDONS.AsNoTracking()
                .Where(a => ids.Contains(a.AddOnId) && a.IsActive).ToListAsync();

        public async Task<AddOn> CreateAsync(AddOn addOn)
        {
            await _context.T_ADDONS.AddAsync(addOn);
            await _context.SaveChangesAsync();
            return addOn;
        }

        public async Task<AddOn> UpdateAsync(AddOn addOn)
        {
            _context.T_ADDONS.Update(addOn);
            await _context.SaveChangesAsync();
            return addOn;
        }
    }
}