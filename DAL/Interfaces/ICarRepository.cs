using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface ICarRepository
    {
        Task<Car> AddCarAsync(Car car);
        Task<Car?> GetCarByIdAsync(int id);
        Task<IEnumerable<Car>> GetCarsByCustomerIdAsync(int customerId);
        Task<IEnumerable<Car>> GetAllAsync();
        Task<Car> UpdateAsync(Car car);
    }
}