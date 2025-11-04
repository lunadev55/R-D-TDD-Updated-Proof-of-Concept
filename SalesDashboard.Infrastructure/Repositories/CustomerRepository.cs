using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly SalesDashboardContext _context;

    public CustomerRepository(SalesDashboardContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        return await _context.Customers
            .Include(c => c.SalesOrders)
            .ThenInclude(o => o.SalesOrderItems)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _context.Customers
            .Include(c => c.SalesOrders)
            .ThenInclude(o => o.SalesOrderItems)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Customer>> GetTopCustomersByRevenueAsync(int count)
    {
        return await _context.Customers
            .Include(c => c.SalesOrders)
            .ThenInclude(o => o.SalesOrderItems)
            .OrderByDescending(c => c.SalesOrders.Sum(o => o.TotalAmount))
            .Take(count)
            .ToListAsync();
    }
}
