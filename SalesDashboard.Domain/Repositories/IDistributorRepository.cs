using SalesDashboard.Domain.Entities;

namespace SalesDashboard.Domain.Repositories;

public interface IDistributorRepository
{
    Task<IEnumerable<Distributor>> GetAllAsync();
    Task<Distributor?> GetByIdAsync(int id);
    Task<IEnumerable<Distributor>> GetByRegionIdAsync(int regionId);
    Task<IEnumerable<Distributor>> GetTopDistributorsByRevenueAsync(int count);
}

