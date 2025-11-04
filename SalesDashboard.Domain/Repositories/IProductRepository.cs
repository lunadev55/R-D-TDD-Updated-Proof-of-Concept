using SalesDashboard.Domain.Entities;

namespace SalesDashboard.Domain.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetTopProductsByRevenueAsync(int count);
}
