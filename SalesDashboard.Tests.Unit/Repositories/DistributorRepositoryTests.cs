using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Infrastructure.Data;
using SalesDashboard.Infrastructure.Repositories;

namespace SalesDashboard.Tests.Unit.Repositories;

public class DistributorRepositoryTests
{
    private SalesDashboardContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<SalesDashboardContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        return new SalesDashboardContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllDistributors()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new DistributorRepository(context);
        
        var region = new Region { Id = 1, Name = "Northeast", Code = "NE" };
        context.Regions.Add(region);
        
        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Chef Vet Distribution", Code = "CVD", RegionId = 1, ExtSalesYTD = 500000, ExtSalesPYTD = 450000 },
            new() { Id = 2, Name = "Leaned Services", Code = "LS", RegionId = 1, ExtSalesYTD = 300000, ExtSalesPYTD = 280000 }
        };
        
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(d => d.Name == "Chef Vet Distribution");
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnDistributor()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new DistributorRepository(context);
        
        var region = new Region { Id = 1, Name = "Northeast", Code = "NE" };
        context.Regions.Add(region);
        
        var distributor = new Distributor 
        { 
            Id = 1, 
            Name = "Chef Vet Distribution", 
            Code = "CVD", 
            RegionId = 1, 
            ExtSalesYTD = 500000, 
            ExtSalesPYTD = 450000 
        };
        
        context.Distributors.Add(distributor);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Chef Vet Distribution");
    }

    [Fact]
    public async Task GetByRegionIdAsync_ShouldFilterByRegion()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new DistributorRepository(context);
        
        var regions = new List<Region>
        {
            new() { Id = 1, Name = "Northeast", Code = "NE" },
            new() { Id = 2, Name = "Southeast", Code = "SE" }
        };
        context.Regions.AddRange(regions);
        
        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Distributor 1", Code = "D1", RegionId = 1 },
            new() { Id = 2, Name = "Distributor 2", Code = "D2", RegionId = 1 },
            new() { Id = 3, Name = "Distributor 3", Code = "D3", RegionId = 2 }
        };
        
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByRegionIdAsync(1);

        // Assert
        result.Should().HaveCount(2);
        result.All(d => d.RegionId == 1).Should().BeTrue();
    }

    [Fact]
    public async Task GetTopDistributorsByRevenueAsync_ShouldReturnTopDistributorsSorted()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new DistributorRepository(context);
        
        var region = new Region { Id = 1, Name = "Northeast", Code = "NE" };
        context.Regions.Add(region);
        
        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Low Revenue", Code = "LR", RegionId = 1, ExtSalesYTD = 100000 },
            new() { Id = 2, Name = "High Revenue", Code = "HR", RegionId = 1, ExtSalesYTD = 500000 },
            new() { Id = 3, Name = "Medium Revenue", Code = "MR", RegionId = 1, ExtSalesYTD = 300000 }
        };
        
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetTopDistributorsByRevenueAsync(2);

        // Assert
        result.Should().HaveCount(2);
        result.First().Name.Should().Be("High Revenue");
        result.Last().Name.Should().Be("Medium Revenue");
    }
}

