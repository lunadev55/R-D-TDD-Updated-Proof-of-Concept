using SalesDashboard.Domain.Entities;
using SalesDashboard.Infrastructure.Data;

namespace SalesDashboard.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(SalesDashboardContext context)
    {
        // Seed Regions if not already seeded
        if (!context.Regions.Any())
        {
            await SeedRegionsAsync(context);
        }

        // Seed Distributors if not already seeded
        if (!context.Distributors.Any())
        {
            await SeedDistributorsAsync(context);
        }

        // Seed Categories if not already seeded
        if (!context.Categories.Any())
        {
            await SeedCategoriesAsync(context);
        }

        // Seed Customers and Products if not already seeded
        if (context.Customers.Any())
            return; // Database already seeded

        await SeedCustomersProductsAndOrdersAsync(context);
    }

    private static async Task SeedRegionsAsync(SalesDashboardContext context)
    {
        // Seed Regions
        var regions = new List<Region>
        {
            new() { Name = "Northeast Nigel", Code = "NE", ExtSalesYTD = 1731713, ExtSalesPYTD = 1364218, GrowthPercentage = 26.93m },
            new() { Name = "Southeast Nigel", Code = "SE", ExtSalesYTD = 1500000, ExtSalesPYTD = 1400000, GrowthPercentage = 7.14m },
            new() { Name = "South Central Nigel", Code = "SC", ExtSalesYTD = 1200000, ExtSalesPYTD = 1150000, GrowthPercentage = 4.35m },
            new() { Name = "Mideast Nigel", Code = "ME", ExtSalesYTD = 900000, ExtSalesPYTD = 850000, GrowthPercentage = 5.88m },
            new() { Name = "Four Corners Nigel", Code = "FC", ExtSalesYTD = 800000, ExtSalesPYTD = 760000, GrowthPercentage = 5.26m },
            new() { Name = "North Central Nigel", Code = "NC", ExtSalesYTD = 750000, ExtSalesPYTD = 720000, GrowthPercentage = 4.17m },
            new() { Name = "West Nigel", Code = "WE", ExtSalesYTD = 850000, ExtSalesPYTD = 820000, GrowthPercentage = 3.66m }
        };
        context.Regions.AddRange(regions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDistributorsAsync(SalesDashboardContext context)
    {
        // Seed Distributors
        var distributors = new List<Distributor>
        {
            new() { Name = "Chef Vet Distribution", Code = "CVD", RegionId = 1, ExtSalesYTD = 106491, ExtSalesPYTD = 156513, GrowthPercentage = -31.97m },
            new() { Name = "Leaned Services", Code = "LS", RegionId = 1, ExtSalesYTD = 28545, ExtSalesPYTD = 32763, GrowthPercentage = -12.87m },
            new() { Name = "Lightning Delivery", Code = "LD", RegionId = 1, ExtSalesYTD = 29591, ExtSalesPYTD = 33070, GrowthPercentage = -10.52m },
            new() { Name = "Deerborne Animal Health", Code = "DAH", RegionId = 2, ExtSalesYTD = 38857, ExtSalesPYTD = 41315, GrowthPercentage = -5.95m },
            new() { Name = "Arygon Distribution", Code = "AD", RegionId = 2, ExtSalesYTD = 19173, ExtSalesPYTD = 21012, GrowthPercentage = -8.75m },
            new() { Name = "All Points Vet Supply", Code = "APVS", RegionId = 3, ExtSalesYTD = 9185, ExtSalesPYTD = 10521, GrowthPercentage = -12.70m },
            new() { Name = "Royale Wholesale", Code = "RW", RegionId = 3, ExtSalesYTD = 15278, ExtSalesPYTD = 16455, GrowthPercentage = -7.15m },
            new() { Name = "Premiere Distributio", Code = "PD", RegionId = 4, ExtSalesYTD = 14943, ExtSalesPYTD = 14968, GrowthPercentage = -0.17m },
            new() { Name = "VICI Wholesale", Code = "VW", RegionId = 4, ExtSalesYTD = 32802, ExtSalesPYTD = 29764, GrowthPercentage = 10.20m },
            new() { Name = "PLX Services", Code = "PLX", RegionId = 5, ExtSalesYTD = 41719, ExtSalesPYTD = 33668, GrowthPercentage = 23.91m },
            new() { Name = "Attacs Distributors", Code = "AT", RegionId = 5, ExtSalesYTD = 28074, ExtSalesPYTD = 16767, GrowthPercentage = 67.43m },
            new() { Name = "Gull & Bryse AH", Code = "GB", RegionId = 6, ExtSalesYTD = 102967, ExtSalesPYTD = 91163, GrowthPercentage = 12.94m },
            new() { Name = "Veterinary Providers", Code = "VP", RegionId = 6, ExtSalesYTD = 187993, ExtSalesPYTD = 165656, GrowthPercentage = 13.48m },
            new() { Name = "Williams-Pelington", Code = "WP", RegionId = 7, ExtSalesYTD = 80742, ExtSalesPYTD = 56778, GrowthPercentage = 42.18m },
            new() { Name = "Lunella", Code = "LU", RegionId = 7, ExtSalesYTD = 135783, ExtSalesPYTD = 103289, GrowthPercentage = 31.45m },
            new() { Name = "Schwinn Distribution", Code = "SD", RegionId = 7, ExtSalesYTD = 329600, ExtSalesPYTD = 256283, GrowthPercentage = 28.61m }
        };
        context.Distributors.AddRange(distributors);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCategoriesAsync(SalesDashboardContext context)
    {
        // Seed Categories
        var categories = new List<Category>
        {
            new() { Name = "Wound Management", ExtSalesYTD = 146118, ExtSalesPYTD = 195917, GrowthPercentage = -25.41m },
            new() { Name = "Dermatologicals", ExtSalesYTD = 196298, ExtSalesPYTD = 209060, GrowthPercentage = -6.10m },
            new() { Name = "Vitamins", ExtSalesYTD = 141400, ExtSalesPYTD = 114826, GrowthPercentage = 23.16m },
            new() { Name = "Grooming", ExtSalesYTD = 100123, ExtSalesPYTD = 73448, GrowthPercentage = 36.34m },
            new() { Name = "General Care", ExtSalesYTD = 45397, ExtSalesPYTD = 41338, GrowthPercentage = 9.82m },
            new() { Name = "Oral Supplements", ExtSalesYTD = 41284, ExtSalesPYTD = 32135, GrowthPercentage = 28.46m },
            new() { Name = "Leg & Hoof Care", ExtSalesYTD = 16652, ExtSalesPYTD = 5660, GrowthPercentage = 194.17m },
            new() { Name = "Injectables", ExtSalesYTD = 16690, ExtSalesPYTD = 3000, GrowthPercentage = 456.33m },
            new() { Name = "Oral Hygiene", ExtSalesYTD = 32899, ExtSalesPYTD = 13860, GrowthPercentage = 137.40m },
            new() { Name = "Cleaners, Disinfectants & Odor Control", ExtSalesYTD = 31284, ExtSalesPYTD = 28974, GrowthPercentage = 7.97m }
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCustomersProductsAndOrdersAsync(SalesDashboardContext context)
    {
        var customers = new List<Customer>
        {
            new Customer { Name = "Acme Corp", Email = "contact@acme.com", Phone = "555-0101", Address = "123 Business St", City = "New York", State = "NY", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-12) },
            new Customer { Name = "Global Tech Solutions", Email = "info@globaltech.com", Phone = "555-0102", Address = "456 Tech Ave", City = "San Francisco", State = "CA", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-10) },
            new Customer { Name = "Innovative Systems", Email = "sales@innovative.com", Phone = "555-0103", Address = "789 Innovation Dr", City = "Austin", State = "TX", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-8) },
            new Customer { Name = "Enterprise Solutions Ltd", Email = "contact@enterprise.com", Phone = "555-0104", Address = "321 Corporate Blvd", City = "Chicago", State = "IL", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-6) },
            new Customer { Name = "Digital Dynamics", Email = "hello@digitaldynamics.com", Phone = "555-0105", Address = "654 Digital Way", City = "Seattle", State = "WA", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-4) },
            new Customer { Name = "Future Industries", Email = "info@future.com", Phone = "555-0106", Address = "987 Future Rd", City = "Boston", State = "MA", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-3) },
            new Customer { Name = "Smart Solutions Inc", Email = "contact@smartsolutions.com", Phone = "555-0107", Address = "147 Smart St", City = "Denver", State = "CO", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-2) },
            new Customer { Name = "Tech Pioneers", Email = "sales@techpioneers.com", Phone = "555-0108", Address = "258 Pioneer Ave", City = "Miami", State = "FL", Country = "USA", CreatedDate = DateTime.Now.AddMonths(-1) }
        };

        var products = new List<Product>
        {
            new Product { Name = "Wound Care Kit", Description = "Complete wound care solution", Category = "Wound Management", CategoryId = 1, Price = 45.99m, StockQuantity = 100, CreatedDate = DateTime.Now.AddMonths(-12) },
            new Product { Name = "Dermatology Spray", Description = "Veterinary dermatological treatment", Category = "Dermatologicals", CategoryId = 2, Price = 32.50m, StockQuantity = 500, CreatedDate = DateTime.Now.AddMonths(-11) },
            new Product { Name = "Multi-Vitamin Pack", Description = "Complete vitamin supplement", Category = "Vitamins", CategoryId = 3, Price = 28.99m, StockQuantity = 50, CreatedDate = DateTime.Now.AddMonths(-10) },
            new Product { Name = "Professional Grooming Kit", Description = "Complete grooming solution", Category = "Grooming", CategoryId = 4, Price = 89.99m, StockQuantity = 200, CreatedDate = DateTime.Now.AddMonths(-9) },
            new Product { Name = "General Health Support", Description = "General care products", Category = "General Care", CategoryId = 5, Price = 24.99m, StockQuantity = 150, CreatedDate = DateTime.Now.AddMonths(-8) },
            new Product { Name = "Oral Health Supplement", Description = "Oral supplement for pets", Category = "Oral Supplements", CategoryId = 6, Price = 18.99m, StockQuantity = 75, CreatedDate = DateTime.Now.AddMonths(-7) },
            new Product { Name = "Hoof Care Treatment", Description = "Leg and hoof care products", Category = "Leg & Hoof Care", CategoryId = 7, Price = 42.99m, StockQuantity = 300, CreatedDate = DateTime.Now.AddMonths(-6) },
            new Product { Name = "Injectable Medication", Description = "Veterinary injectable treatment", Category = "Injectables", CategoryId = 8, Price = 125.99m, StockQuantity = 25, CreatedDate = DateTime.Now.AddMonths(-5) },
            new Product { Name = "Dental Hygiene Kit", Description = "Oral hygiene products", Category = "Oral Hygiene", CategoryId = 9, Price = 35.99m, StockQuantity = 200, CreatedDate = DateTime.Now.AddMonths(-4) },
            new Product { Name = "Disinfectant Solution", Description = "Professional cleaning solution", Category = "Cleaners, Disinfectants & Odor Control", CategoryId = 10, Price = 29.99m, StockQuantity = 400, CreatedDate = DateTime.Now.AddMonths(-3) }
        };

        context.Customers.AddRange(customers);
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // Generate sales orders with realistic data
        var random = new Random(42); // Fixed seed for consistent data
        var salesOrders = new List<SalesOrder>();
        var salesOrderItems = new List<SalesOrderItem>();

        for (int month = 0; month < 12; month++)
        {
            var baseDate = DateTime.Now.AddMonths(-month);
            var ordersInMonth = random.Next(15, 35); // 15-35 orders per month

            for (int i = 0; i < ordersInMonth; i++)
            {
                var customer = customers[random.Next(customers.Count)];
                var orderDate = baseDate.AddDays(-random.Next(0, 30));
                
                var order = new SalesOrder
                {
                    CustomerId = customer.Id,
                    OrderDate = orderDate,
                    Status = random.Next(100) < 85 ? "Completed" : (random.Next(100) < 50 ? "Processing" : "Shipped"),
                    ShippingAddress = customer.Address,
                    TotalAmount = 0 // Will be calculated from items
                };

                salesOrders.Add(order);

                // Add 1-5 items per order
                var itemCount = random.Next(1, 6);
                decimal orderTotal = 0;

                for (int j = 0; j < itemCount; j++)
                {
                    var product = products[random.Next(products.Count)];
                    var quantity = random.Next(1, 4);
                    var unitPrice = product.Price * (decimal)(0.8 + random.NextDouble() * 0.4); // ±20% price variation
                    var totalPrice = quantity * unitPrice;

                    var item = new SalesOrderItem
                    {
                        SalesOrder = order,
                        ProductId = product.Id,
                        Quantity = quantity,
                        UnitPrice = unitPrice,
                        TotalPrice = totalPrice
                    };

                    salesOrderItems.Add(item);
                    orderTotal += totalPrice;
                }

                order.TotalAmount = orderTotal;
            }
        }

        context.SalesOrders.AddRange(salesOrders);
        await context.SaveChangesAsync();

        // Update order items with correct SalesOrderId
        foreach (var item in salesOrderItems)
        {
            item.SalesOrderId = item.SalesOrder.Id;
        }

        context.SalesOrderItems.AddRange(salesOrderItems);
        await context.SaveChangesAsync();
    }
}
