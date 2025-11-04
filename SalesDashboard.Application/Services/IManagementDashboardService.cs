using SalesDashboard.Application.DTOs;

namespace SalesDashboard.Application.Services;

public interface IManagementDashboardService
{
    Task<ManagementDashboardDto> GetManagementDashboardAsync();
    Task<IEnumerable<RegionAnalysisDto>> GetRegionAnalysisAsync();
    Task<IEnumerable<DistributorAnalysisDto>> GetDistributorAnalysisAsync(int? regionId = null);
    Task<IEnumerable<CategoryAnalysisDto>> GetCategoryAnalysisAsync();
    Task<IEnumerable<CustomerAnalysisDto>> GetCustomerAnalysisAsync(int count = 20);
}

