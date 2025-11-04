using SalesDashboard.Application.DTOs;

namespace SalesDashboard.Application.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    Task<IEnumerable<CustomerDto>> GetTopCustomersAsync(int count = 10);
    Task<IEnumerable<ProductDto>> GetTopProductsAsync(int count = 10);
    Task<IEnumerable<SalesOrderDto>> GetRecentOrdersAsync(int count = 20);
    Task<IEnumerable<SalesOrderDto>> GetFilteredOrdersAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        int? customerId = null,
        string? sortBy = null,
        bool sortDescending = true);
}
