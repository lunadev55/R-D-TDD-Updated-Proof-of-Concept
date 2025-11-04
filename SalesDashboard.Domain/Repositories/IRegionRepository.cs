using SalesDashboard.Domain.Entities;

namespace SalesDashboard.Domain.Repositories;

public interface IRegionRepository
{
    Task<IEnumerable<Region>> GetAllAsync();
    Task<Region?> GetByIdAsync(int id);
    Task<Region?> GetRegionWithDistributorsAsync(int id);
    Task<IEnumerable<Region>> GetRegionsWithDistributorsAsync();
}

