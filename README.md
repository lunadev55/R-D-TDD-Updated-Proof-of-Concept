# Sales Dashboard POC - Onion Architecture with AI-Assisted Development

This project demonstrates a proof of concept for combining R&D best practices with AI tooling, showcasing how to approach development efforts using modern architectural patterns and AI assistance.

## Architecture Overview

The project implements **Jeffrey Palermo's Onion Architecture** with clear separation of concerns:

- **Domain Layer** (Core): Business entities and repository interfaces
- **Application Layer**: Business logic, DTOs, and use cases  
- **Infrastructure Layer**: Data access, EF Core, SQL Server implementation
- **Web Layer**: Blazor Server UI components

## Technology Stack

- **Frontend**: Blazor Server (.NET 9)
- **Backend**: .NET 9
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework Core 9
- **UI Framework**: Bootstrap 5 + Font Awesome
- **Architecture**: Onion Architecture with Dependency Injection

## Key Features

### Dashboard
- Real-time sales metrics and KPIs
- Monthly revenue trends
- Revenue distribution by state
- Top customers and products tables
- Recent orders with filtering and sorting

### Data Management
- Seeded database with realistic sales data
- Customer management with revenue tracking
- Product performance analytics
- Order filtering by date range and sorting options

### Architecture Benefits
- **Dependency Inversion**: All dependencies point inward to the domain
- **Testability**: Clean separation allows for easy unit testing
- **Maintainability**: Changes to external concerns don't affect business logic
- **Scalability**: Loosely coupled layers support future enhancements

## Getting Started

### Prerequisites
- .NET 9 SDK
- SQL Server LocalDB (included with Visual Studio)

### Running the Application

1. **Clone and navigate to the project**
   ```bash
   cd SalesDashboard
   ```

2. **Build the solution**
   ```bash
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run --project SalesDashboard.Web
   ```

4. **Access the dashboard**
   - Open your browser to `https://localhost:5001` or `http://localhost:5000`
   - The database will be automatically created and seeded with sample data

## Project Structure

```
SalesDashboard/
├── SalesDashboard.Domain/           # Core business entities and interfaces
│   ├── Entities/                    # Customer, Product, SalesOrder, etc.
│   └── Repositories/                # Repository interfaces
├── SalesDashboard.Application/      # Business logic and DTOs
│   ├── DTOs/                        # Data Transfer Objects
│   └── Services/                    # Application services
├── SalesDashboard.Infrastructure/   # Data access and external concerns
│   ├── Data/                        # EF Core DbContext and seeding
│   └── Repositories/                # Repository implementations
└── SalesDashboard.Web/             # Blazor UI components
    └── Components/
        ├── Layout/                  # Layout components
        └── Pages/                   # Dashboard, Orders, Customers, Products
```

## Onion Architecture Implementation

### Dependency Flow
- **Web Layer** → **Application Layer** → **Domain Layer**
- **Infrastructure Layer** → **Domain Layer**
- All dependencies point inward toward the domain core

### Key Patterns
- **Repository Pattern**: Abstracts data access
- **Dependency Injection**: Enables loose coupling
- **Service Layer**: Encapsulates business logic
- **DTO Pattern**: Separates internal models from API contracts

## Development Approach

This project demonstrates:

1. **AI-Assisted Development**: Using AI tools to accelerate development while maintaining architectural integrity
2. **Best Practices**: Following established patterns and principles
3. **Separation of Concerns**: Clear boundaries between layers
4. **Testable Design**: Architecture that supports comprehensive testing
5. **Scalable Foundation**: Structure that supports future growth

## Sample Data

The application includes seeded data with:
- 8 customers across different US states
- 8 products in various categories
- 12 months of realistic sales transactions
- Multiple order statuses and varying order values

## Future Enhancements

- Add comprehensive unit and integration tests
- Implement real-time updates with SignalR
- Add authentication and authorization
- Extend filtering and reporting capabilities
- Add data export functionality
- Implement caching strategies

## Learning Outcomes

This POC demonstrates:
- How AI can accelerate development without compromising architecture
- The benefits of Onion Architecture for maintainable applications
- Effective use of dependency injection in .NET applications
- Building responsive dashboards with Blazor Server
- Implementing clean separation between business logic and data access
