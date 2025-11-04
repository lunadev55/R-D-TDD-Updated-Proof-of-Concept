using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Repositories;

public class DistributorRepository : IDistributorRepository
{
    private readonly SalesDashboardContext _context;

    public DistributorRepository(SalesDashboardContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Distributor>> GetAllAsync()
    {
        return await _context.Distributors
            .Include(d => d.Region)
            .ToListAsync();
    }

    public async Task<Distributor?> GetByIdAsync(int id)
    {
        return await _context.Distributors
            .Include(d => d.Region)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<IEnumerable<Distributor>> GetByRegionIdAsync(int regionId)
    {
        return await _context.Distributors
            .Include(d => d.Region)
            .Where(d => d.RegionId == regionId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Distributor>> GetTopDistributorsByRevenueAsync(int count)
    {
        return await _context.Distributors
            .Include(d => d.Region)
            .OrderByDescending(d => d.ExtSalesYTD)
            .Take(count)
            .ToListAsync();
    }
}

