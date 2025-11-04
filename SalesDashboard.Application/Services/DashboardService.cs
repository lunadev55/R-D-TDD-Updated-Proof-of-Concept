using SalesDashboard.Application.DTOs;
using SalesDashboard.Domain.Repositories;

namespace SalesDashboard.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly ISalesRepository _salesRepository;

    public DashboardService(
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        ISalesRepository salesRepository)
    {
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _salesRepository = salesRepository;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var totalRevenue = await _salesRepository.GetTotalRevenueAsync();
        var allOrders = await _salesRepository.GetAllAsync();
        var allCustomers = await _customerRepository.GetAllAsync();
        var revenueByState = await _salesRepository.GetRevenueByStateAsync();

        var monthlyRevenue = new List<MonthlyRevenueDto>();
        var currentDate = DateTime.Now;
        
        for (int i = 11; i >= 0; i--)
        {
            var targetDate = currentDate.AddMonths(-i);
            var revenue = await _salesRepository.GetRevenueByMonthAsync(targetDate.Year, targetDate.Month);
            var ordersInMonth = allOrders.Count(o => o.OrderDate.Year == targetDate.Year && o.OrderDate.Month == targetDate.Month);
            
            monthlyRevenue.Add(new MonthlyRevenueDto
            {
                Month = targetDate.ToString("MMM yyyy"),
                Revenue = revenue,
                OrderCount = ordersInMonth
            });
        }

        return new DashboardSummaryDto
        {
            TotalRevenue = totalRevenue,
            TotalOrders = allOrders.Count(),
            TotalCustomers = allCustomers.Count(),
            RevenueGrowth = CalculateGrowthRate(monthlyRevenue),
            MonthlyRevenue = monthlyRevenue,
            RevenueByState = revenueByState
        };
    }

    public async Task<IEnumerable<CustomerDto>> GetTopCustomersAsync(int count = 10)
    {
        var customers = await _customerRepository.GetTopCustomersByRevenueAsync(count);
        return customers.Select(c => new CustomerDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            City = c.City,
            State = c.State,
            Country = c.Country,
            TotalRevenue = c.SalesOrders.Sum(o => o.TotalAmount),
            TotalOrders = c.SalesOrders.Count
        });
    }

    public async Task<IEnumerable<ProductDto>> GetTopProductsAsync(int count = 10)
    {
        var products = await _productRepository.GetTopProductsByRevenueAsync(count);
        return products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
            TotalRevenue = p.SalesOrderItems.Sum(i => i.TotalPrice),
            TotalSold = p.SalesOrderItems.Sum(i => i.Quantity)
        });
    }

    public async Task<IEnumerable<SalesOrderDto>> GetRecentOrdersAsync(int count = 20)
    {
        var orders = await _salesRepository.GetAllAsync();
        return orders
            .OrderByDescending(o => o.OrderDate)
            .Take(count)
            .Select(o => new SalesOrderDto
            {
                Id = o.Id,
                CustomerName = o.Customer.Name,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                ItemCount = o.SalesOrderItems.Count
            });
    }

    public async Task<IEnumerable<SalesOrderDto>> GetFilteredOrdersAsync(
        DateTime? startDate = null,
        DateTime? endDate = null,
        int? customerId = null,
        string? sortBy = null,
        bool sortDescending = true)
    {
        var orders = await _salesRepository.GetAllAsync();
        
        var filteredOrders = orders.AsQueryable();

        if (startDate.HasValue)
            filteredOrders = filteredOrders.Where(o => o.OrderDate >= startDate.Value);

        if (endDate.HasValue)
            filteredOrders = filteredOrders.Where(o => o.OrderDate <= endDate.Value);

        if (customerId.HasValue)
            filteredOrders = filteredOrders.Where(o => o.CustomerId == customerId.Value);

        // Apply sorting
        filteredOrders = sortBy?.ToLower() switch
        {
            "date" => sortDescending 
                ? filteredOrders.OrderByDescending(o => o.OrderDate)
                : filteredOrders.OrderBy(o => o.OrderDate),
            "amount" => sortDescending
                ? filteredOrders.OrderByDescending(o => o.TotalAmount)
                : filteredOrders.OrderBy(o => o.TotalAmount),
            "customer" => sortDescending
                ? filteredOrders.OrderByDescending(o => o.Customer.Name)
                : filteredOrders.OrderBy(o => o.Customer.Name),
            _ => filteredOrders.OrderByDescending(o => o.OrderDate)
        };

        return filteredOrders.Select(o => new SalesOrderDto
        {
            Id = o.Id,
            CustomerName = o.Customer.Name,
            OrderDate = o.OrderDate,
            TotalAmount = o.TotalAmount,
            Status = o.Status,
            ItemCount = o.SalesOrderItems.Count
        });
    }

    private static decimal CalculateGrowthRate(List<MonthlyRevenueDto> monthlyRevenue)
    {
        if (monthlyRevenue.Count < 2) return 0;
        
        var currentMonth = monthlyRevenue[^1].Revenue;
        var previousMonth = monthlyRevenue[^2].Revenue;
        
        if (previousMonth == 0) return 0;
        
        return ((currentMonth - previousMonth) / previousMonth) * 100;
    }
}
