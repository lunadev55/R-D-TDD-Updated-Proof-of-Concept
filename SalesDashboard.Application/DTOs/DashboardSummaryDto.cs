namespace SalesDashboard.Application.DTOs;

public class DashboardSummaryDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCustomers { get; set; }
    public decimal RevenueGrowth { get; set; }
    public List<MonthlyRevenueDto> MonthlyRevenue { get; set; } = new();
    public Dictionary<string, decimal> RevenueByState { get; set; } = new();
}

public class MonthlyRevenueDto
{
    public string Month { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}
