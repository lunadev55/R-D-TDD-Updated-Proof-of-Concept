namespace SalesDashboard.Domain.Entities;

public class Region
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public decimal ExtSalesYTD { get; set; }
    public decimal ExtSalesPYTD { get; set; }
    public decimal GrowthPercentage { get; set; }
    
    public ICollection<Distributor> Distributors { get; set; } = new List<Distributor>();
}

