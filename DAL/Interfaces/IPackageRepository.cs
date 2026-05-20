using GreenCarWash.Models;

namespace GreenCarWash.DAL.Interfaces
{
    public interface IPackageRepository
    {
        Task<ServicePackage?> GetPackageByIdAsync(int id);
        Task<IEnumerable<ServicePackage>> GetAllActivePackagesAsync();
        Task<IEnumerable<ServicePackage>> GetAllAsync();
        Task<ServicePackage> CreateAsync(ServicePackage package);
        Task<ServicePackage> UpdateAsync(ServicePackage package);
    }
}