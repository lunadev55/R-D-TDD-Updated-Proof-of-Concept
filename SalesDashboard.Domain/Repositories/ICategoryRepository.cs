using SalesDashboard.Domain.Entities;

namespace SalesDashboard.Domain.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<IEnumerable<Category>> GetCategoryHierarchyAsync();
    Task<IEnumerable<Category>> GetTopLevelCategoriesAsync();
    Task<decimal> GetCategoryRevenueAsync(int categoryId);
}

