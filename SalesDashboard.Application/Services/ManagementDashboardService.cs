using SalesDashboard.Application.DTOs;
using SalesDashboard.Domain.Repositories;

namespace SalesDashboard.Application.Services;

public class ManagementDashboardService : IManagementDashboardService
{
    private readonly IRegionRepository _regionRepository;
    private readonly IDistributorRepository _distributorRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ISalesRepository _salesRepository;
    private readonly ICustomerRepository _customerRepository;

    public ManagementDashboardService(
        IRegionRepository regionRepository,
        IDistributorRepository distributorRepository,
        ICategoryRepository categoryRepository,
        ISalesRepository salesRepository,
        ICustomerRepository customerRepository)
    {
        _regionRepository = regionRepository;
        _distributorRepository = distributorRepository;
        _categoryRepository = categoryRepository;
        _salesRepository = salesRepository;
        _customerRepository = customerRepository;
    }

    public async Task<ManagementDashboardDto> GetManagementDashboardAsync()
    {
        var regionAnalysis = await GetRegionAnalysisAsync();
        var distributorAnalysis = await GetDistributorAnalysisAsync();
        var categoryAnalysis = await GetCategoryAnalysisAsync();
        var customerAnalysis = await GetCustomerAnalysisAsync();

        var totalYTD = regionAnalysis.Sum(r => r.ExtSalesYTD);
        var totalPYTD = regionAnalysis.Sum(r => r.ExtSalesPYTD);
        var totalGrowth = totalYTD - totalPYTD;
        var totalGrowthPercentage = totalPYTD > 0 ? (totalGrowth / totalPYTD) * 100 : 0;

        return new ManagementDashboardDto
        {
            TotalExtSalesYTD = totalYTD,
            TotalExtSalesPYTD = totalPYTD,
            TotalGrowthAmount = totalGrowth,
            TotalGrowthPercentage = totalGrowthPercentage,
            RegionAnalysis = regionAnalysis,
            DistributorAnalysis = distributorAnalysis,
            CategoryAnalysis = categoryAnalysis,
            CustomerAnalysis = customerAnalysis
        };
    }

    public async Task<IEnumerable<RegionAnalysisDto>> GetRegionAnalysisAsync()
    {
        var regions = await _regionRepository.GetRegionsWithDistributorsAsync();

        return regions.Select(r =>
        {
            var growthAmount = r.ExtSalesYTD - r.ExtSalesPYTD;
            var growthPercentage = r.ExtSalesPYTD > 0 ? (growthAmount / r.ExtSalesPYTD) * 100 : 0;

            return new RegionAnalysisDto
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                ExtSalesYTD = r.ExtSalesYTD,
                ExtSalesPYTD = r.ExtSalesPYTD,
                GrowthAmount = growthAmount,
                GrowthPercentage = growthPercentage,
                DistributorCount = r.Distributors.Count
            };
        }).OrderByDescending(r => r.ExtSalesYTD);
    }

    public async Task<IEnumerable<DistributorAnalysisDto>> GetDistributorAnalysisAsync(int? regionId = null)
    {
        var distributors = regionId.HasValue
            ? await _distributorRepository.GetByRegionIdAsync(regionId.Value)
            : await _distributorRepository.GetAllAsync();

        return distributors.Select(d =>
        {
            var growthAmount = d.ExtSalesYTD - d.ExtSalesPYTD;
            var growthPercentage = d.ExtSalesPYTD > 0 ? (growthAmount / d.ExtSalesPYTD) * 100 : 0;

            return new DistributorAnalysisDto
            {
                Id = d.Id,
                Name = d.Name,
                Code = d.Code,
                RegionName = d.Region?.Name ?? string.Empty,
                ExtSalesYTD = d.ExtSalesYTD,
                ExtSalesPYTD = d.ExtSalesPYTD,
                GrowthAmount = growthAmount,
                GrowthPercentage = growthPercentage
            };
        }).OrderByDescending(d => d.ExtSalesYTD);
    }

    public async Task<IEnumerable<CategoryAnalysisDto>> GetCategoryAnalysisAsync()
    {
        var categories = await _categoryRepository.GetTopLevelCategoriesAsync();

        return categories.Select(c => MapCategoryToDto(c)).OrderByDescending(c => c.ExtSalesYTD);
    }

    public async Task<IEnumerable<CustomerAnalysisDto>> GetCustomerAnalysisAsync(int count = 20)
    {
        var customers = await _customerRepository.GetTopCustomersByRevenueAsync(count);
        var currentYear = DateTime.Now.Year;
        var previousYear = currentYear - 1;

        return customers.Select(c =>
        {
            var ytdOrders = c.SalesOrders.Where(o => o.OrderDate.Year == currentYear);
            var pytdOrders = c.SalesOrders.Where(o => o.OrderDate.Year == previousYear);

            var ytdSales = ytdOrders.Sum(o => o.TotalAmount);
            var pytdSales = pytdOrders.Sum(o => o.TotalAmount);
            var growthAmount = ytdSales - pytdSales;
            var growthPercentage = pytdSales > 0 ? (growthAmount / pytdSales) * 100 : 0;

            return new CustomerAnalysisDto
            {
                Id = c.Id,
                Name = c.Name,
                City = c.City,
                State = c.State,
                ExtSalesYTD = ytdSales,
                ExtSalesPYTD = pytdSales,
                GrowthAmount = growthAmount,
                GrowthPercentage = growthPercentage
            };
        }).OrderByDescending(c => c.ExtSalesYTD);
    }

    private CategoryAnalysisDto MapCategoryToDto(Domain.Entities.Category category)
    {
        var growthAmount = category.ExtSalesYTD - category.ExtSalesPYTD;
        var growthPercentage = category.ExtSalesPYTD > 0 ? (growthAmount / category.ExtSalesPYTD) * 100 : 0;

        return new CategoryAnalysisDto
        {
            Id = category.Id,
            Name = category.Name,
            ExtSalesYTD = category.ExtSalesYTD,
            ExtSalesPYTD = category.ExtSalesPYTD,
            GrowthAmount = growthAmount,
            GrowthPercentage = growthPercentage,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            SubCategories = category.SubCategories.Select(sc => MapCategoryToDto(sc)).ToList()
        };
    }
}

