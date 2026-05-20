using GreenCarWash.DAL.Interfaces;
using GreenCarWash.Data;
using GreenCarWash.Models;
using Microsoft.EntityFrameworkCore;

namespace GreenCarWash.DAL
{
    public class PackageRepository : IPackageRepository
    {
        private readonly ApplicationContext _context;

        public PackageRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<ServicePackage?> GetPackageByIdAsync(int id)
            => await _context.T_SERVICE_PACKAGES.AsNoTracking()
                .FirstOrDefaultAsync(p => p.PackageId == id);

        public async Task<IEnumerable<ServicePackage>> GetAllActivePackagesAsync()
            => await _context.T_SERVICE_PACKAGES.AsNoTracking()
                .Where(p => p.IsActive).ToListAsync();

        public async Task<IEnumerable<ServicePackage>> GetAllAsync()
            => await _context.T_SERVICE_PACKAGES.AsNoTracking()
                .OrderBy(p => p.PackageId).ToListAsync();

        public async Task<ServicePackage> CreateAsync(ServicePackage package)
        {
            await _context.T_SERVICE_PACKAGES.AddAsync(package);
            await _context.SaveChangesAsync();
            return package;
        }

        public async Task<ServicePackage> UpdateAsync(ServicePackage package)
        {
            _context.T_SERVICE_PACKAGES.Update(package);
            await _context.SaveChangesAsync();
            return package;
        }
    }
}