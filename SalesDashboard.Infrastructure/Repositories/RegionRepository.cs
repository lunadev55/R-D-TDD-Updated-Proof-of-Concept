using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Repositories;

public class RegionRepository : IRegionRepository
{
    private readonly SalesDashboardContext _context;

    public RegionRepository(SalesDashboardContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Region>> GetAllAsync()
    {
        return await _context.Regions.ToListAsync();
    }

    public async Task<Region?> GetByIdAsync(int id)
    {
        return await _context.Regions.FindAsync(id);
    }

    public async Task<Region?> GetRegionWithDistributorsAsync(int id)
    {
        return await _context.Regions
            .Include(r => r.Distributors)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Region>> GetRegionsWithDistributorsAsync()
    {
        return await _context.Regions
            .Include(r => r.Distributors)
            .ToListAsync();
    }
}

