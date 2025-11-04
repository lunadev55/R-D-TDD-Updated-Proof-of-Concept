using SalesDashboard.Domain.Entities;

namespace SalesDashboard.Domain.Repositories;

public interface ICustomerRepository
{
    Task<IEnumerable<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<IEnumerable<Customer>> GetTopCustomersByRevenueAsync(int count);
}
