namespace SalesDashboard.Application.DTOs;

public class CategoryAnalysisDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ExtSalesYTD { get; set; }
    public decimal ExtSalesPYTD { get; set; }
    public decimal GrowthAmount { get; set; }
    public decimal GrowthPercentage { get; set; }
    public int? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public List<CategoryAnalysisDto> SubCategories { get; set; } = new();
}

