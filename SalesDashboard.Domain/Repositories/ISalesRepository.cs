using SalesDashboard.Domain.Entities;

namespace SalesDashboard.Domain.Repositories;

public interface ISalesRepository
{
    Task<IEnumerable<SalesOrder>> GetAllAsync();
    Task<SalesOrder?> GetByIdAsync(int id);
    Task<IEnumerable<SalesOrder>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalRevenueAsync();
    Task<decimal> GetRevenueByMonthAsync(int year, int month);
    Task<IEnumerable<SalesOrder>> GetOrdersByCustomerAsync(int customerId);
    Task<Dictionary<string, decimal>> GetRevenueByStateAsync();
}
