using FluentAssertions;
using Moq;
using SalesDashboard.Application.Services;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Domain.Repositories;

namespace SalesDashboard.Tests.Unit.Services;

public class ManagementDashboardServiceTests
{
    private readonly Mock<IRegionRepository> _mockRegionRepo;
    private readonly Mock<IDistributorRepository> _mockDistributorRepo;
    private readonly Mock<ICategoryRepository> _mockCategoryRepo;
    private readonly Mock<ISalesRepository> _mockSalesRepo;
    private readonly Mock<ICustomerRepository> _mockCustomerRepo;
    private readonly ManagementDashboardService _service;

    public ManagementDashboardServiceTests()
    {
        _mockRegionRepo = new Mock<IRegionRepository>();
        _mockDistributorRepo = new Mock<IDistributorRepository>();
        _mockCategoryRepo = new Mock<ICategoryRepository>();
        _mockSalesRepo = new Mock<ISalesRepository>();
        _mockCustomerRepo = new Mock<ICustomerRepository>();

        _service = new ManagementDashboardService(
            _mockRegionRepo.Object,
            _mockDistributorRepo.Object,
            _mockCategoryRepo.Object,
            _mockSalesRepo.Object,
            _mockCustomerRepo.Object
        );
    }

    [Fact]
    public async Task GetRegionAnalysisAsync_ShouldReturnRegionsWithGrowthCalculations()
    {
        // Arrange
        var regions = new List<Region>
        {
            new() 
            { 
                Id = 1, 
                Name = "Northeast Nigel", 
                Code = "NE", 
                ExtSalesYTD = 1100000, 
                ExtSalesPYTD = 1000000,
                Distributors = new List<Distributor>
                {
                    new() { Id = 1, Name = "Dist1", RegionId = 1 },
                    new() { Id = 2, Name = "Dist2", RegionId = 1 }
                }
            },
            new() 
            { 
                Id = 2, 
                Name = "Southeast Nigel", 
                Code = "SE", 
                ExtSalesYTD = 900000, 
                ExtSalesPYTD = 1000000,
                Distributors = new List<Distributor>()
            }
        };

        _mockRegionRepo.Setup(r => r.GetRegionsWithDistributorsAsync())
            .ReturnsAsync(regions);

        // Act
        var result = await _service.GetRegionAnalysisAsync();

        // Assert
        result.Should().HaveCount(2);
        
        var northeastRegion = result.First(r => r.Name == "Northeast Nigel");
        northeastRegion.ExtSalesYTD.Should().Be(1100000);
        northeastRegion.ExtSalesPYTD.Should().Be(1000000);
        northeastRegion.GrowthAmount.Should().Be(100000);
        northeastRegion.GrowthPercentage.Should().Be(10);
        northeastRegion.DistributorCount.Should().Be(2);

        var southeastRegion = result.First(r => r.Name == "Southeast Nigel");
        southeastRegion.GrowthAmount.Should().Be(-100000);
        southeastRegion.GrowthPercentage.Should().Be(-10);
    }

    [Fact]
    public async Task GetDistributorAnalysisAsync_WithoutRegionFilter_ShouldReturnAllDistributors()
    {
        // Arrange
        var distributors = new List<Distributor>
        {
            new() 
            { 
                Id = 1, 
                Name = "Chef Vet Distribution", 
                Code = "CVD", 
                RegionId = 1,
                ExtSalesYTD = 500000, 
                ExtSalesPYTD = 450000,
                Region = new Region { Id = 1, Name = "Northeast Nigel" }
            },
            new() 
            { 
                Id = 2, 
                Name = "Leaned Services", 
                Code = "LS", 
                RegionId = 1,
                ExtSalesYTD = 300000, 
                ExtSalesPYTD = 350000,
                Region = new Region { Id = 1, Name = "Northeast Nigel" }
            }
        };

        _mockDistributorRepo.Setup(r => r.GetAllAsync())
            .ReturnsAsync(distributors);

        // Act
        var result = await _service.GetDistributorAnalysisAsync();

        // Assert
        result.Should().HaveCount(2);
        
        var chefVet = result.First(d => d.Name == "Chef Vet Distribution");
        chefVet.RegionName.Should().Be("Northeast Nigel");
        chefVet.GrowthAmount.Should().Be(50000);
        chefVet.GrowthPercentage.Should().BeApproximately(11.11m, 0.01m);

        var leaned = result.First(d => d.Name == "Leaned Services");
        leaned.GrowthAmount.Should().Be(-50000);
        leaned.GrowthPercentage.Should().BeApproximately(-14.29m, 0.01m);
    }

    [Fact]
    public async Task GetDistributorAnalysisAsync_WithRegionFilter_ShouldReturnFilteredDistributors()
    {
        // Arrange
        var distributors = new List<Distributor>
        {
            new() 
            { 
                Id = 1, 
                Name = "Distributor 1", 
                Code = "D1", 
                RegionId = 1,
                ExtSalesYTD = 500000, 
                ExtSalesPYTD = 450000,
                Region = new Region { Id = 1, Name = "Northeast" }
            }
        };

        _mockDistributorRepo.Setup(r => r.GetByRegionIdAsync(1))
            .ReturnsAsync(distributors);

        // Act
        var result = await _service.GetDistributorAnalysisAsync(1);

        // Assert
        result.Should().HaveCount(1);
        result.First().RegionName.Should().Be("Northeast");
    }

    [Fact]
    public async Task GetCategoryAnalysisAsync_ShouldReturnCategoriesWithHierarchy()
    {
        // Arrange
        var categories = new List<Category>
        {
            new() 
            { 
                Id = 1, 
                Name = "Wound Management", 
                ExtSalesYTD = 150000, 
                ExtSalesPYTD = 200000,
                ParentCategoryId = null,
                SubCategories = new List<Category>()
            },
            new() 
            { 
                Id = 2, 
                Name = "Vitamins", 
                ExtSalesYTD = 140000, 
                ExtSalesPYTD = 115000,
                ParentCategoryId = null,
                SubCategories = new List<Category>()
            }
        };

        _mockCategoryRepo.Setup(r => r.GetTopLevelCategoriesAsync())
            .ReturnsAsync(categories);

        // Act
        var result = await _service.GetCategoryAnalysisAsync();

        // Assert
        result.Should().HaveCount(2);
        
        var woundManagement = result.First(c => c.Name == "Wound Management");
        woundManagement.GrowthAmount.Should().Be(-50000);
        woundManagement.GrowthPercentage.Should().Be(-25);

        var vitamins = result.First(c => c.Name == "Vitamins");
        vitamins.GrowthAmount.Should().BeApproximately(25000, 0.01m);
        vitamins.GrowthPercentage.Should().BeApproximately(21.74m, 0.01m);
    }

    [Fact]
    public async Task GetCustomerAnalysisAsync_ShouldReturnTopCustomersWithYTDPYTDMetrics()
    {
        // Arrange
        var currentYear = DateTime.Now.Year;
        var previousYear = currentYear - 1;

        var customers = new List<Customer>
        {
            new() 
            { 
                Id = 1, 
                Name = "Franklin Lakes Veterinary Clinic", 
                City = "Franklin Lakes",
                State = "MA",
                SalesOrders = new List<SalesOrder>
                {
                    new() { OrderDate = new DateTime(currentYear, 1, 15), TotalAmount = 5000 },
                    new() { OrderDate = new DateTime(currentYear, 2, 15), TotalAmount = 4058 },
                    new() { OrderDate = new DateTime(previousYear, 1, 15), TotalAmount = 3000 },
                    new() { OrderDate = new DateTime(previousYear, 2, 15), TotalAmount = 3286 }
                }
            },
            new() 
            { 
                Id = 2, 
                Name = "Cooke's Pet Clinic", 
                City = "Cooke",
                State = "IA",
                SalesOrders = new List<SalesOrder>
                {
                    new() { OrderDate = new DateTime(currentYear, 3, 15), TotalAmount = 4604 },
                    new() { OrderDate = new DateTime(previousYear, 3, 15), TotalAmount = 6555 }
                }
            }
        };

        _mockCustomerRepo.Setup(r => r.GetTopCustomersByRevenueAsync(20))
            .ReturnsAsync(customers);

        // Act
        var result = await _service.GetCustomerAnalysisAsync(20);

        // Assert
        result.Should().HaveCount(2);
        
        var franklin = result.First(c => c.Name == "Franklin Lakes Veterinary Clinic");
        franklin.ExtSalesYTD.Should().Be(9058);
        franklin.ExtSalesPYTD.Should().Be(6286);
        franklin.GrowthAmount.Should().Be(2772);
        franklin.GrowthPercentage.Should().BeApproximately(44.10m, 0.01m);

        var cookes = result.First(c => c.Name == "Cooke's Pet Clinic");
        cookes.ExtSalesYTD.Should().Be(4604);
        cookes.ExtSalesPYTD.Should().Be(6555);
        cookes.GrowthAmount.Should().Be(-1951);
        cookes.GrowthPercentage.Should().BeApproximately(-29.76m, 0.01m);
    }

    [Fact]
    public async Task GetManagementDashboardAsync_ShouldAggregateAllAnalysisData()
    {
        // Arrange
        var regions = new List<Region>
        {
            new() { Id = 1, Name = "Northeast", ExtSalesYTD = 1000000, ExtSalesPYTD = 900000, Distributors = new List<Distributor>() }
        };

        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Dist1", ExtSalesYTD = 500000, ExtSalesPYTD = 450000, Region = new Region { Name = "Northeast" } }
        };

        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Category1", ExtSalesYTD = 150000, ExtSalesPYTD = 140000, SubCategories = new List<Category>() }
        };

        var customers = new List<Customer>
        {
            new() 
            { 
                Id = 1, 
                Name = "Customer1", 
                City = "City1", 
                State = "ST1",
                SalesOrders = new List<SalesOrder>
                {
                    new() { OrderDate = DateTime.Now, TotalAmount = 10000 }
                }
            }
        };

        _mockRegionRepo.Setup(r => r.GetRegionsWithDistributorsAsync()).ReturnsAsync(regions);
        _mockDistributorRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(distributors);
        _mockCategoryRepo.Setup(r => r.GetTopLevelCategoriesAsync()).ReturnsAsync(categories);
        _mockCustomerRepo.Setup(r => r.GetTopCustomersByRevenueAsync(20)).ReturnsAsync(customers);

        // Act
        var result = await _service.GetManagementDashboardAsync();

        // Assert
        result.Should().NotBeNull();
        result.RegionAnalysis.Should().HaveCount(1);
        result.DistributorAnalysis.Should().HaveCount(1);
        result.CategoryAnalysis.Should().HaveCount(1);
        result.CustomerAnalysis.Should().HaveCount(1);
        result.TotalExtSalesYTD.Should().Be(1000000);
        result.TotalExtSalesPYTD.Should().Be(900000);
        result.TotalGrowthAmount.Should().Be(100000);
        result.TotalGrowthPercentage.Should().BeApproximately(11.11m, 0.01m);
    }
}

