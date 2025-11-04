using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly SalesDashboardContext _context;

    public ProductRepository(SalesDashboardContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.SalesOrderItems)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.SalesOrderItems)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> GetTopProductsByRevenueAsync(int count)
    {
        return await _context.Products
            .Include(p => p.SalesOrderItems)
            .OrderByDescending(p => p.SalesOrderItems.Sum(i => i.TotalPrice))
            .Take(count)
            .ToListAsync();
    }
}
