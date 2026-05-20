using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    public class PromoCodeRepository : IPromoCodeRepository
    {
        private readonly ApplicationContext _context;

        public PromoCodeRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<PromoCode?> GetByIdAsync(int id)
            => await _context.T_PROMO_CODES.AsNoTracking()
                .FirstOrDefaultAsync(p => p.PromoCodeId == id);

        public async Task<PromoCode?> GetByCodeAsync(string code)
            => await _context.T_PROMO_CODES.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Code == code && p.IsActive
                                     && p.ExpiryDate >= DateTime.UtcNow);

        public async Task<IEnumerable<PromoCode>> GetAllAsync()
            => await _context.T_PROMO_CODES.AsNoTracking()
                .OrderByDescending(p => p.ExpiryDate).ToListAsync();

        public async Task<PromoCode> CreateAsync(PromoCode promoCode)
        {
            await _context.T_PROMO_CODES.AddAsync(promoCode);
            await _context.SaveChangesAsync();
            return promoCode;
        }

        public async Task<PromoCode> UpdateAsync(PromoCode promoCode)
        {
            _context.T_PROMO_CODES.Update(promoCode);
            await _context.SaveChangesAsync();
            return promoCode;
        }
    }
}