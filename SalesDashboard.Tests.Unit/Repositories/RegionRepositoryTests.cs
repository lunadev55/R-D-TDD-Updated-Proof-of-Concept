using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Infrastructure.Data;
using SalesDashboard.Infrastructure.Repositories;

namespace SalesDashboard.Tests.Unit.Repositories;

public class RegionRepositoryTests
{
    private SalesDashboardContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<SalesDashboardContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        return new SalesDashboardContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllRegions()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new RegionRepository(context);
        
        var regions = new List<Region>
        {
            new() { Id = 1, Name = "Northeast Nigel", Code = "NE", ExtSalesYTD = 1000000, ExtSalesPYTD = 900000, GrowthPercentage = 11.11m },
            new() { Id = 2, Name = "Southeast Nigel", Code = "SE", ExtSalesYTD = 800000, ExtSalesPYTD = 750000, GrowthPercentage = 6.67m }
        };
        
        context.Regions.AddRange(regions);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(r => r.Name == "Northeast Nigel");
        result.Should().Contain(r => r.Name == "Southeast Nigel");
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnRegion()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new RegionRepository(context);
        
        var region = new Region 
        { 
            Id = 1, 
            Name = "Northeast Nigel", 
            Code = "NE", 
            ExtSalesYTD = 1000000, 
            ExtSalesPYTD = 900000, 
            GrowthPercentage = 11.11m 
        };
        
        context.Regions.Add(region);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Northeast Nigel");
        result.Code.Should().Be("NE");
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new RegionRepository(context);

        // Act
        var result = await repository.GetByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetRegionWithDistributorsAsync_ShouldIncludeDistributors()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new RegionRepository(context);
        
        var region = new Region 
        { 
            Id = 1, 
            Name = "Northeast Nigel", 
            Code = "NE", 
            ExtSalesYTD = 1000000, 
            ExtSalesPYTD = 900000, 
            GrowthPercentage = 11.11m 
        };
        
        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Chef Vet Distribution", Code = "CVD", RegionId = 1, ExtSalesYTD = 500000, ExtSalesPYTD = 450000 },
            new() { Id = 2, Name = "Leaned Services", Code = "LS", RegionId = 1, ExtSalesYTD = 300000, ExtSalesPYTD = 280000 }
        };
        
        context.Regions.Add(region);
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetRegionWithDistributorsAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Distributors.Should().HaveCount(2);
        result.Distributors.Should().Contain(d => d.Name == "Chef Vet Distribution");
    }

    [Fact]
    public async Task GetRegionsWithDistributorsAsync_ShouldReturnAllRegionsWithDistributors()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new RegionRepository(context);
        
        var regions = new List<Region>
        {
            new() { Id = 1, Name = "Northeast Nigel", Code = "NE" },
            new() { Id = 2, Name = "Southeast Nigel", Code = "SE" }
        };
        
        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Distributor 1", Code = "D1", RegionId = 1 },
            new() { Id = 2, Name = "Distributor 2", Code = "D2", RegionId = 2 }
        };
        
        context.Regions.AddRange(regions);
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetRegionsWithDistributorsAsync();

        // Assert
        result.Should().HaveCount(2);
        result.All(r => r.Distributors.Any()).Should().BeTrue();
    }
}

