using SalesDashboard.Domain.Entities;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Tests.Integration.Helpers;

public static class TestDataSeeder
{
    public static async Task SeedTestDataAsync(SalesDashboardContext context)
    {
        // Clear existing data
        context.SalesOrderItems.RemoveRange(context.SalesOrderItems);
        context.SalesOrders.RemoveRange(context.SalesOrders);
        context.Products.RemoveRange(context.Products);
        context.Categories.RemoveRange(context.Categories);
        context.Customers.RemoveRange(context.Customers);
        context.Distributors.RemoveRange(context.Distributors);
        context.Regions.RemoveRange(context.Regions);
        await context.SaveChangesAsync();

        // Seed Regions
        var regions = new List<Region>
        {
            new() { Id = 1, Name = "Northeast Nigel", Code = "NE", ExtSalesYTD = 1731713, ExtSalesPYTD = 1364218, GrowthPercentage = 26.93m },
            new() { Id = 2, Name = "Southeast Nigel", Code = "SE", ExtSalesYTD = 1500000, ExtSalesPYTD = 1400000, GrowthPercentage = 7.14m },
            new() { Id = 3, Name = "South Central Nigel", Code = "SC", ExtSalesYTD = 1200000, ExtSalesPYTD = 1100000, GrowthPercentage = 9.09m }
        };
        context.Regions.AddRange(regions);
        await context.SaveChangesAsync();

        // Seed Distributors
        var distributors = new List<Distributor>
        {
            new() { Id = 1, Name = "Chef Vet Distribution", Code = "CVD", RegionId = 1, ExtSalesYTD = 106491, ExtSalesPYTD = 156513, GrowthPercentage = -31.97m },
            new() { Id = 2, Name = "Leaned Services", Code = "LS", RegionId = 1, ExtSalesYTD = 28545, ExtSalesPYTD = 32763, GrowthPercentage = -12.87m },
            new() { Id = 3, Name = "Lightning Delivery", Code = "LD", RegionId = 1, ExtSalesYTD = 29591, ExtSalesPYTD = 33070, GrowthPercentage = -10.52m },
            new() { Id = 4, Name = "Deerborne Animal Health", Code = "DAH", RegionId = 2, ExtSalesYTD = 38857, ExtSalesPYTD = 41315, GrowthPercentage = -5.95m },
            new() { Id = 5, Name = "Arygon Distribution", Code = "AD", RegionId = 2, ExtSalesYTD = 19173, ExtSalesPYTD = 21012, GrowthPercentage = -8.75m }
        };
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();

        // Seed Categories
        var categories = new List<Category>
        {
            new() { Id = 1, Name = "Wound Management", ExtSalesYTD = 146118, ExtSalesPYTD = 195917, GrowthPercentage = -25.41m },
            new() { Id = 2, Name = "Dermatologicals", ExtSalesYTD = 196298, ExtSalesPYTD = 209060, GrowthPercentage = -6.10m },
            new() { Id = 3, Name = "Vitamins", ExtSalesYTD = 141400, ExtSalesPYTD = 114826, GrowthPercentage = 23.16m },
            new() { Id = 4, Name = "Grooming", ExtSalesYTD = 100123, ExtSalesPYTD = 73448, GrowthPercentage = 36.34m },
            new() { Id = 5, Name = "General Care", ExtSalesYTD = 45397, ExtSalesPYTD = 41338, GrowthPercentage = 9.82m },
            new() { Id = 6, Name = "Oral Supplements", ExtSalesYTD = 41284, ExtSalesPYTD = 32135, GrowthPercentage = 28.46m }
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        // Seed Customers
        var customers = new List<Customer>
        {
            new() { Id = 1, Name = "Franklin Lakes Veterinary Clinic", City = "Franklin Lakes", State = "MA", Email = "contact@flvc.com", Phone = "555-0001", CreatedDate = DateTime.Now.AddYears(-2) },
            new() { Id = 2, Name = "Cooke's Pet Clinic", City = "Cooke", State = "IA", Email = "info@cookespet.com", Phone = "555-0002", CreatedDate = DateTime.Now.AddYears(-1) },
            new() { Id = 3, Name = "Hillcrest Pet Hospital", City = "Hillcrest", State = "NE", Email = "contact@hillcrestph.com", Phone = "555-0003", CreatedDate = DateTime.Now.AddMonths(-6) }
        };
        context.Customers.AddRange(customers);
        await context.SaveChangesAsync();

        // Seed Products
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Wound Care Kit", Category = "Wound Management", CategoryId = 1, Price = 45.99m, StockQuantity = 100, CreatedDate = DateTime.Now.AddMonths(-12) },
            new() { Id = 2, Name = "Dermatology Spray", Category = "Dermatologicals", CategoryId = 2, Price = 32.50m, StockQuantity = 150, CreatedDate = DateTime.Now.AddMonths(-10) },
            new() { Id = 3, Name = "Multi-Vitamin Pack", Category = "Vitamins", CategoryId = 3, Price = 28.99m, StockQuantity = 200, CreatedDate = DateTime.Now.AddMonths(-8) },
            new() { Id = 4, Name = "Professional Grooming Kit", Category = "Grooming", CategoryId = 4, Price = 89.99m, StockQuantity = 75, CreatedDate = DateTime.Now.AddMonths(-6) }
        };
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // Seed Sales Orders
        var currentYear = DateTime.Now.Year;
        var previousYear = currentYear - 1;

        var orders = new List<SalesOrder>
        {
            // Current Year Orders
            new() { Id = 1, CustomerId = 1, OrderDate = new DateTime(currentYear, 1, 15), TotalAmount = 5000, Status = "Completed", ShippingAddress = "123 Main St" },
            new() { Id = 2, CustomerId = 1, OrderDate = new DateTime(currentYear, 2, 20), TotalAmount = 4058, Status = "Completed", ShippingAddress = "123 Main St" },
            new() { Id = 3, CustomerId = 2, OrderDate = new DateTime(currentYear, 3, 10), TotalAmount = 4604, Status = "Completed", ShippingAddress = "456 Oak Ave" },
            new() { Id = 4, CustomerId = 3, OrderDate = new DateTime(currentYear, 4, 5), TotalAmount = 1480, Status = "Completed", ShippingAddress = "789 Pine Rd" },
            
            // Previous Year Orders
            new() { Id = 5, CustomerId = 1, OrderDate = new DateTime(previousYear, 1, 15), TotalAmount = 3000, Status = "Completed", ShippingAddress = "123 Main St" },
            new() { Id = 6, CustomerId = 1, OrderDate = new DateTime(previousYear, 2, 20), TotalAmount = 3286, Status = "Completed", ShippingAddress = "123 Main St" },
            new() { Id = 7, CustomerId = 2, OrderDate = new DateTime(previousYear, 3, 10), TotalAmount = 6555, Status = "Completed", ShippingAddress = "456 Oak Ave" },
            new() { Id = 8, CustomerId = 3, OrderDate = new DateTime(previousYear, 4, 5), TotalAmount = 5931, Status = "Completed", ShippingAddress = "789 Pine Rd" }
        };
        context.SalesOrders.AddRange(orders);
        await context.SaveChangesAsync();

        // Seed Sales Order Items
        var orderItems = new List<SalesOrderItem>
        {
            new() { Id = 1, SalesOrderId = 1, ProductId = 1, Quantity = 50, UnitPrice = 45.99m, TotalPrice = 2299.50m },
            new() { Id = 2, SalesOrderId = 1, ProductId = 2, Quantity = 40, UnitPrice = 32.50m, TotalPrice = 1300m },
            new() { Id = 3, SalesOrderId = 2, ProductId = 3, Quantity = 100, UnitPrice = 28.99m, TotalPrice = 2899m },
            new() { Id = 4, SalesOrderId = 3, ProductId = 4, Quantity = 30, UnitPrice = 89.99m, TotalPrice = 2699.70m },
            new() { Id = 5, SalesOrderId = 4, ProductId = 1, Quantity = 20, UnitPrice = 45.99m, TotalPrice = 919.80m }
        };
        context.SalesOrderItems.AddRange(orderItems);
        await context.SaveChangesAsync();
    }
}

