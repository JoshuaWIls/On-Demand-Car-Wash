using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface IPromoCodeRepository
    {
        Task<PromoCode?> GetByIdAsync(int id);
        Task<PromoCode?> GetByCodeAsync(string code);
        Task<IEnumerable<PromoCode>> GetAllAsync();
        Task<PromoCode> CreateAsync(PromoCode promoCode);
        Task<PromoCode> UpdateAsync(PromoCode promoCode);
    }
}