using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Repositories;

public class SalesRepository : ISalesRepository
{
    private readonly SalesDashboardContext _context;

    public SalesRepository(SalesDashboardContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<SalesOrder>> GetAllAsync()
    {
        return await _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.SalesOrderItems)
            .ThenInclude(i => i.Product)
            .ToListAsync();
    }

    public async Task<SalesOrder?> GetByIdAsync(int id)
    {
        return await _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.SalesOrderItems)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<IEnumerable<SalesOrder>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.SalesOrderItems)
            .ThenInclude(i => i.Product)
            .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.SalesOrders.SumAsync(o => o.TotalAmount);
    }

    public async Task<decimal> GetRevenueByMonthAsync(int year, int month)
    {
        return await _context.SalesOrders
            .Where(o => o.OrderDate.Year == year && o.OrderDate.Month == month)
            .SumAsync(o => o.TotalAmount);
    }

    public async Task<IEnumerable<SalesOrder>> GetOrdersByCustomerAsync(int customerId)
    {
        return await _context.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.SalesOrderItems)
            .ThenInclude(i => i.Product)
            .Where(o => o.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task<Dictionary<string, decimal>> GetRevenueByStateAsync()
    {
        return await _context.SalesOrders
            .Include(o => o.Customer)
            .GroupBy(o => o.Customer.State)
            .Select(g => new { State = g.Key, Revenue = g.Sum(o => o.TotalAmount) })
            .ToDictionaryAsync(x => x.State, x => x.Revenue);
    }
}
