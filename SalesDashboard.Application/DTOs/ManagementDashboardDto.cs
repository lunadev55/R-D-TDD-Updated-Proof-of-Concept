namespace SalesDashboard.Application.DTOs;

public class ManagementDashboardDto
{
    public decimal TotalExtSalesYTD { get; set; }
    public decimal TotalExtSalesPYTD { get; set; }
    public decimal TotalGrowthAmount { get; set; }
    public decimal TotalGrowthPercentage { get; set; }
    public IEnumerable<RegionAnalysisDto> RegionAnalysis { get; set; } = new List<RegionAnalysisDto>();
    public IEnumerable<DistributorAnalysisDto> DistributorAnalysis { get; set; } = new List<DistributorAnalysisDto>();
    public IEnumerable<CategoryAnalysisDto> CategoryAnalysis { get; set; } = new List<CategoryAnalysisDto>();
    public IEnumerable<CustomerAnalysisDto> CustomerAnalysis { get; set; } = new List<CustomerAnalysisDto>();
}

