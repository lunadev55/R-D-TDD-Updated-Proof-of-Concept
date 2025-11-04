using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using SalesDashboard.Domain.Entities;
using SalesDashboard.Infrastructure.Data;
using SalesDashboard.Infrastructure.Repositories;

namespace SalesDashboard.Tests.Unit.Repositories;

public class CategoryRepositoryTests
{
    private SalesDashboardContext GetInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<SalesDashboardContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        return new SalesDashboardContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCategories()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new CategoryRepository(context);
        
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Wound Management", ExtSalesYTD = 150000, ExtSalesPYTD = 200000 },
            new() { Id = 2, Name = "Vitamins", ExtSalesYTD = 140000, ExtSalesPYTD = 115000 }
        };
        
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(c => c.Name == "Wound Management");
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ShouldReturnCategory()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new CategoryRepository(context);
        
        var category = new Category 
        { 
            Id = 1, 
            Name = "Wound Management", 
            ExtSalesYTD = 150000, 
            ExtSalesPYTD = 200000 
        };
        
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Wound Management");
    }

    [Fact]
    public async Task GetCategoryHierarchyAsync_ShouldReturnCategoriesWithSubcategories()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new CategoryRepository(context);
        
        var parentCategory = new Category 
        { 
            Id = 1, 
            Name = "Medical Supplies", 
            ExtSalesYTD = 500000 
        };
        
        var subCategories = new List<Category>
        {
            new() { Id = 2, Name = "Wound Management", ParentCategoryId = 1, ExtSalesYTD = 150000 },
            new() { Id = 3, Name = "Dermatologicals", ParentCategoryId = 1, ExtSalesYTD = 200000 }
        };
        
        context.Categories.Add(parentCategory);
        context.Categories.AddRange(subCategories);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetCategoryHierarchyAsync();

        // Assert
        result.Should().HaveCount(3);
        var parent = result.FirstOrDefault(c => c.Id == 1);
        parent.Should().NotBeNull();
        parent!.SubCategories.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetTopLevelCategoriesAsync_ShouldReturnOnlyParentCategories()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new CategoryRepository(context);
        
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Medical Supplies", ParentCategoryId = null, ExtSalesYTD = 500000 },
            new() { Id = 2, Name = "Wound Management", ParentCategoryId = 1, ExtSalesYTD = 150000 },
            new() { Id = 3, Name = "Vitamins", ParentCategoryId = null, ExtSalesYTD = 140000 }
        };
        
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetTopLevelCategoriesAsync();

        // Assert
        result.Should().HaveCount(2);
        result.All(c => c.ParentCategoryId == null).Should().BeTrue();
    }

    [Fact]
    public async Task GetCategoryRevenueAsync_ShouldCalculateRevenueFromProducts()
    {
        // Arrange
        using var context = GetInMemoryContext();
        var repository = new CategoryRepository(context);
        
        var category = new Category { Id = 1, Name = "Wound Management" };
        context.Categories.Add(category);
        
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Product 1", CategoryId = 1, Price = 100 },
            new() { Id = 2, Name = "Product 2", CategoryId = 1, Price = 200 }
        };
        context.Products.AddRange(products);
        
        var customer = new Customer { Id = 1, Name = "Test Customer" };
        context.Customers.Add(customer);
        
        var orders = new List<SalesOrder>
        {
            new() { Id = 1, CustomerId = 1, OrderDate = DateTime.Now, TotalAmount = 0 }
        };
        context.SalesOrders.AddRange(orders);
        
        var orderItems = new List<SalesOrderItem>
        {
            new() { Id = 1, SalesOrderId = 1, ProductId = 1, Quantity = 10, UnitPrice = 100, TotalPrice = 1000 },
            new() { Id = 2, SalesOrderId = 1, ProductId = 2, Quantity = 5, UnitPrice = 200, TotalPrice = 1000 }
        };
        context.SalesOrderItems.AddRange(orderItems);
        
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetCategoryRevenueAsync(1);

        // Assert
        result.Should().Be(2000);
    }
}

