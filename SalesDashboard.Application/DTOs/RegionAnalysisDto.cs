namespace SalesDashboard.Application.DTOs;

public class RegionAnalysisDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal ExtSalesYTD { get; set; }
    public decimal ExtSalesPYTD { get; set; }
    public decimal GrowthAmount { get; set; }
    public decimal GrowthPercentage { get; set; }
    public int DistributorCount { get; set; }
}

