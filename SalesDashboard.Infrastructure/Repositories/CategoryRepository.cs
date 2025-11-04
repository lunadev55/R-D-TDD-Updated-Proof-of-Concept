using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly SalesDashboardContext _context;

    public CategoryRepository(SalesDashboardContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _context.Categories.FindAsync(id);
    }

    public async Task<IEnumerable<Category>> GetCategoryHierarchyAsync()
    {
        return await _context.Categories
            .Include(c => c.SubCategories)
            .Include(c => c.ParentCategory)
            .ToListAsync();
    }

    public async Task<IEnumerable<Category>> GetTopLevelCategoriesAsync()
    {
        return await _context.Categories
            .Where(c => c.ParentCategoryId == null)
            .Include(c => c.SubCategories)
            .ToListAsync();
    }

    public async Task<decimal> GetCategoryRevenueAsync(int categoryId)
    {
        var revenue = await _context.Products
            .Where(p => p.CategoryId == categoryId)
            .SelectMany(p => p.SalesOrderItems)
            .SumAsync(oi => oi.TotalPrice);

        return revenue;
    }
}

