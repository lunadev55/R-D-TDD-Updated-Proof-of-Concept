using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SalesDashboard.Application.Services;
using SalesDashboard.Infrastructure.Data;
using SalesDashboard.Infrastructure.Repositories;
using SalesDashboard.Tests.Integration.Helpers;

namespace SalesDashboard.Tests.Integration;

public class ManagementDashboardIntegrationTests : IAsyncLifetime
{
    private SalesDashboardContext _context = null!;
    private ManagementDashboardService _service = null!;

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SalesDashboardContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new SalesDashboardContext(options);
        await TestDataSeeder.SeedTestDataAsync(_context);

        // Setup repositories and service
        var regionRepo = new RegionRepository(_context);
        var distributorRepo = new DistributorRepository(_context);
        var categoryRepo = new CategoryRepository(_context);
        var salesRepo = new SalesRepository(_context);
        var customerRepo = new CustomerRepository(_context);

        _service = new ManagementDashboardService(
            regionRepo,
            distributorRepo,
            categoryRepo,
            salesRepo,
            customerRepo
        );
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
    }

    [Fact]
    public async Task GetRegionAnalysisAsync_ShouldReturnRegionsWithCorrectCalculations()
    {
        // Act
        var result = await _service.GetRegionAnalysisAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCountGreaterThan(0);

        var northeastRegion = result.FirstOrDefault(r => r.Name == "Northeast Nigel");
        northeastRegion.Should().NotBeNull();
        northeastRegion!.ExtSalesYTD.Should().Be(1731713);
        northeastRegion.ExtSalesPYTD.Should().Be(1364218);
        northeastRegion.GrowthAmount.Should().Be(367495);
        northeastRegion.GrowthPercentage.Should().BeApproximately(26.93m, 0.01m);
        northeastRegion.DistributorCount.Should().Be(3);
    }

    [Fact]
    public async Task GetDistributorAnalysisAsync_WithoutFilter_ShouldReturnAllDistributors()
    {
        // Act
        var result = await _service.GetDistributorAnalysisAsync();

        // Assert
        result.Should().HaveCount(5);

        var chefVet = result.FirstOrDefault(d => d.Name == "Chef Vet Distribution");
        chefVet.Should().NotBeNull();
        chefVet!.ExtSalesYTD.Should().Be(106491);
        chefVet.ExtSalesPYTD.Should().Be(156513);
        chefVet.RegionName.Should().Be("Northeast Nigel");
        chefVet.GrowthPercentage.Should().BeApproximately(-31.97m, 0.01m);
    }

    [Fact]
    public async Task GetDistributorAnalysisAsync_WithRegionFilter_ShouldReturnOnlyRegionDistributors()
    {
        // Act
        var result = await _service.GetDistributorAnalysisAsync(regionId: 1);

        // Assert
        result.Should().HaveCount(3);
        result.All(d => d.RegionName == "Northeast Nigel").Should().BeTrue();
    }

    [Fact]
    public async Task GetCategoryAnalysisAsync_ShouldReturnCategoriesOrderedByRevenue()
    {
        // Act
        var result = await _service.GetCategoryAnalysisAsync();

        // Assert
        result.Should().HaveCount(6);

        var topCategory = result.First();
        topCategory.Name.Should().Be("Dermatologicals");
        topCategory.ExtSalesYTD.Should().Be(196298);

        var vitamins = result.FirstOrDefault(c => c.Name == "Vitamins");
        vitamins.Should().NotBeNull();
        vitamins!.GrowthPercentage.Should().BeApproximately(23.14m, 0.1m);
    }

    [Fact]
    public async Task GetCustomerAnalysisAsync_ShouldCalculateYTDAndPYTDCorrectly()
    {
        // Act
        var result = await _service.GetCustomerAnalysisAsync(20);

        // Assert
        result.Should().HaveCountGreaterThan(0);

        var franklin = result.FirstOrDefault(c => c.Name == "Franklin Lakes Veterinary Clinic");
        franklin.Should().NotBeNull();
        franklin!.ExtSalesYTD.Should().Be(9058); // 5000 + 4058
        franklin.ExtSalesPYTD.Should().Be(6286); // 3000 + 3286
        franklin.GrowthAmount.Should().Be(2772);
        franklin.GrowthPercentage.Should().BeApproximately(44.10m, 0.01m);

        var cookes = result.FirstOrDefault(c => c.Name == "Cooke's Pet Clinic");
        cookes.Should().NotBeNull();
        cookes!.ExtSalesYTD.Should().Be(4604);
        cookes.ExtSalesPYTD.Should().Be(6555);
        cookes.GrowthAmount.Should().Be(-1951);
        cookes.GrowthPercentage.Should().BeApproximately(-29.76m, 0.01m);
    }

    [Fact]
    public async Task GetManagementDashboardAsync_ShouldAggregateAllDataCorrectly()
    {
        // Act
        var result = await _service.GetManagementDashboardAsync();

        // Assert
        result.Should().NotBeNull();
        result.RegionAnalysis.Should().HaveCount(3);
        result.DistributorAnalysis.Should().HaveCount(5);
        result.CategoryAnalysis.Should().HaveCount(6);
        result.CustomerAnalysis.Should().HaveCountGreaterThan(0);

        result.TotalExtSalesYTD.Should().BeGreaterThan(0);
        result.TotalExtSalesPYTD.Should().BeGreaterThan(0);
        result.TotalGrowthAmount.Should().Be(result.TotalExtSalesYTD - result.TotalExtSalesPYTD);
    }

    [Fact]
    public async Task FullStackTest_DatabaseToDTO_ShouldMaintainDataIntegrity()
    {
        // This test verifies the entire stack from database through repositories to service to DTOs

        // Arrange - Data is already seeded

        // Act - Get data through full stack
        var regions = await _service.GetRegionAnalysisAsync();
        var distributors = await _service.GetDistributorAnalysisAsync();
        var categories = await _service.GetCategoryAnalysisAsync();
        var customers = await _service.GetCustomerAnalysisAsync();

        // Assert - Verify data integrity
        regions.Should().NotBeEmpty();
        distributors.Should().NotBeEmpty();
        categories.Should().NotBeEmpty();
        customers.Should().NotBeEmpty();

        // Verify growth calculations are consistent
        foreach (var region in regions)
        {
            var expectedGrowth = region.ExtSalesYTD - region.ExtSalesPYTD;
            region.GrowthAmount.Should().Be(expectedGrowth);

            if (region.ExtSalesPYTD > 0)
            {
                var expectedPercentage = (expectedGrowth / region.ExtSalesPYTD) * 100;
                region.GrowthPercentage.Should().BeApproximately(expectedPercentage, 0.01m);
            }
        }

        // Verify distributor-region relationships
        var northeastDistributors = distributors.Where(d => d.RegionName == "Northeast Nigel");
        northeastDistributors.Should().HaveCount(3);
    }
}

