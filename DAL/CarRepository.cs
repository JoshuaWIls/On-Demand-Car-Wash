using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    public class CarRepository : ICarRepository
    {
        private readonly ApplicationContext _context;

        public CarRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Car> AddCarAsync(Car car)
        {
            await _context.T_CARS.AddAsync(car);
            await _context.SaveChangesAsync();
            return car;
        }

        public async Task<Car?> GetCarByIdAsync(int id)
            => await _context.T_CARS.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CarId == id);

        public async Task<IEnumerable<Car>> GetCarsByCustomerIdAsync(int customerId)
            => await _context.T_CARS.AsNoTracking()
                .Where(c => c.CustomerId == customerId && c.IsActive).ToListAsync();

        public async Task<IEnumerable<Car>> GetAllAsync()
            => await _context.T_CARS.AsNoTracking()
                .Include(c => c.Customer).OrderBy(c => c.CarId).ToListAsync();

        public async Task<Car> UpdateAsync(Car car)
        {
            _context.T_CARS.Update(car);
            await _context.SaveChangesAsync();
            return car;
        }
    }
}