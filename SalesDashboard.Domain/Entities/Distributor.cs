namespace SalesDashboard.Domain.Entities;

public class Distributor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int RegionId { get; set; }
    public decimal ExtSalesYTD { get; set; }
    public decimal ExtSalesPYTD { get; set; }
    public decimal GrowthPercentage { get; set; }
    
    public Region Region { get; set; } = null!;
}

