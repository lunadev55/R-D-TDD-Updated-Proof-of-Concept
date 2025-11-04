# Sales Dashboard - Onion Architecture with TDD and AI-Assisted Development

## Project Update - V2.0

**This is an updated version of the original Sales Dashboard PoC**, now featuring a comprehensive **Management Dashboard** built using **Test-Driven Development (TDD)** methodologies.

### What's New in This Update

This update extends the original proof of concept with:

- **Management Dashboard**: A new advanced analytics screen with:
  - Regional sales analysis with visual charts
  - Distributor performance tracking
  - Category revenue analysis with interactive treemap visualization
  - Top customer analysis with growth metrics

- **Test-Driven Development (TDD)**: Following TDD best practices:
  - Tests written **before** implementation
  - Comprehensive unit tests (20+ tests) using xUnit and Moq
  - Full-stack integration tests (7+ tests) validating end-to-end functionality
  - 100% test coverage for new features
  - All tests passing before feature completion

- **Enhanced Architecture**: Extended domain model with:
  - New entities: Regions, Distributors, Categories
  - Repository pattern implementations with dependency injection
  - Service layer following SOLID principles
  - DTO pattern for clean data transfer

This project demonstrates a proof of concept for combining R&D best practices with AI tooling, showcasing how to approach development efforts using modern architectural patterns, TDD methodologies, and AI assistance.

## Architecture Overview

The project implements **Jeffrey Palermo's Onion Architecture** with clear separation of concerns:

- **Domain Layer** (Core): Business entities and repository interfaces
- **Application Layer**: Business logic, DTOs, and use cases  
- **Infrastructure Layer**: Data access, EF Core, SQL Server implementation
- **Web Layer**: Blazor Server UI components

## Technology Stack

- **Frontend**: Blazor Server (.NET 9), Radzen Blazor Components
- **Backend**: .NET 9
- **Database**: SQL Server (Docker Container)
- **ORM**: Entity Framework Core 9
- **UI Framework**: Bootstrap 5, Font Awesome, Radzen Blazor
- **Architecture**: Onion Architecture with Dependency Injection
- **Testing**: xUnit, Moq, FluentAssertions, EF Core InMemory
- **Charting**: Radzen Charts, Custom Treemap Visualizations

## Key Features

### Main Dashboard
- Real-time sales metrics and KPIs
- Monthly revenue trends
- Revenue distribution by state
- Top customers and products tables
- Recent orders with filtering and sorting

### Management Dashboard (New in V2.0)
- **Region Analysis**: 
  - Visual horizontal bar charts showing regional sales performance
  - Color-coded regions for easy identification
  - Comparative YTD vs PYTD metrics with growth percentages
  - Distributor count per region
  
- **Distributor Analysis**:
  - Comprehensive distributor performance table
  - Regional affiliation mapping
  - Growth tracking with color-coded indicators
  - Sortable and filterable data grid

- **Category Analysis**:
  - Interactive treemap visualization showing category revenue proportions
  - Color-coded by growth performance (high, medium, low, negative)
  - Detailed category table with hierarchical support
  - YTD and PYTD comparison metrics

- **Customer Analysis**:
  - Top customers ranked by revenue
  - Geographic distribution (city, state)
  - Growth percentage tracking
  - Comprehensive revenue analytics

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
- Docker Desktop (for SQL Server container)
- SQL Server 2022 in Docker (included in setup)

### Running the Application

1. **Start SQL Server in Docker** (if not already running)
   ```bash
   docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" \
     -p 1433:1433 --name salesdashboard-sql -d \
     mcr.microsoft.com/mssql/server:2022-latest
   ```

2. **Clone and navigate to the project**
   ```bash
   cd SalesDashboard
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the tests** (optional but recommended)
   ```bash
   dotnet test
   ```

5. **Run the application**
   ```bash
   dotnet run --project SalesDashboard.Web
   ```

6. **Access the dashboards**
   - Open your browser to `https://localhost:5001` or `http://localhost:5000`
   - Navigate to **Home** for the main dashboard
   - Navigate to **Management Dashboard** for the new analytics screen
   - The database will be automatically created and seeded with sample data on first run

## Project Structure

```
SalesDashboard/
├── SalesDashboard.Domain/           # Core business entities and interfaces
│   ├── Entities/                    # Customer, Product, SalesOrder, Region, 
│   │                                # Distributor, Category
│   └── Repositories/                # Repository interfaces (ICustomerRepository,
│                                    # IRegionRepository, IDistributorRepository, etc.)
├── SalesDashboard.Application/      # Business logic and DTOs
│   ├── DTOs/                        # Data Transfer Objects for all entities
│   └── Services/                    # DashboardService, ManagementDashboardService
├── SalesDashboard.Infrastructure/   # Data access and external concerns
│   ├── Data/                        # EF Core DbContext, migrations, and seeding
│   └── Repositories/                # Repository implementations
├── SalesDashboard.Web/             # Blazor UI components
│   └── Components/
│       ├── Layout/                  # Layout components
│       └── Pages/                   # Home, Management, Orders, Customers, Products
├── SalesDashboard.Tests.Unit/      # Unit tests (TDD)
│   ├── Repositories/                # Repository unit tests with Moq
│   └── Services/                    # Service layer unit tests
└── SalesDashboard.Tests.Integration/ # Integration tests (TDD)
    └── Helpers/                     # Test data seeding helpers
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

1. **Test-Driven Development (TDD)**: 
   - Red-Green-Refactor cycle for new features
   - Tests written before implementation code
   - Unit tests with Moq for isolated component testing
   - Integration tests validating full-stack scenarios
   - Continuous test execution ensuring code quality

2. **AI-Assisted Development**: Using AI tools to accelerate development while maintaining architectural integrity and TDD discipline

3. **Best Practices**: 
   - SOLID principles
   - Repository pattern for data access
   - Dependency injection for loose coupling
   - DTO pattern for data transfer
   - Clean code and maintainability

4. **Separation of Concerns**: Clear boundaries between layers with well-defined interfaces

5. **Testable Design**: Architecture that supports comprehensive testing at all levels

6. **Scalable Foundation**: Structure that supports future growth and feature additions

## Sample Data

The application includes seeded data with:
- **8 customers** across different US states
- **8 products** in various categories (linked to category entities)
- **7 regions** (Northeast, Southeast, South Central, Mideast, etc.)
- **16 distributors** mapped to regions
- **10 product categories** (Wound Management, Dermatologicals, Vitamins, etc.)
- **12 months** of realistic sales transactions
- Multiple order statuses and varying order values
- Comparative YTD (Year-to-Date) and PYTD (Prior Year-to-Date) metrics

## Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run unit tests only
dotnet test SalesDashboard.Tests.Unit

# Run integration tests only
dotnet test SalesDashboard.Tests.Integration
```

### Test Coverage

- **Unit Tests** (20+ tests):
  - Repository layer tests with EF Core InMemory
  - Service layer tests with Moq for dependencies
  - All business logic validated in isolation

- **Integration Tests** (7+ tests):
  - Full-stack validation from service to database
  - InMemory database for isolated test environment
  - End-to-end data flow verification

## Future Enhancements

- ✅ ~~Add comprehensive unit and integration tests~~ (Completed in V2.0)
- Implement real-time updates with SignalR
- Add authentication and authorization
- Extend filtering and reporting capabilities
- Add data export functionality (Excel, PDF, CSV)
- Implement caching strategies
- Add more interactive visualizations
- Implement drill-down capabilities in charts

## Learning Outcomes

This project demonstrates:

### TDD Methodology
- How to implement Test-Driven Development in a real-world application
- Writing tests before implementation to drive design
- Using Moq for effective unit testing with mocked dependencies
- Creating integration tests that validate full-stack behavior
- The Red-Green-Refactor cycle in practice

### Architecture & Design
- How AI can accelerate development without compromising architectural integrity
- The benefits of Onion Architecture for maintainable applications
- Effective use of dependency injection in .NET applications
- Repository pattern for clean data access abstraction
- Service layer pattern for business logic encapsulation

### Modern .NET Development
- Building responsive dashboards with Blazor Server
- Implementing clean separation between business logic and data access
- Using EF Core with migrations for database management
- Leveraging Radzen Blazor components for rich UI
- Creating interactive data visualizations

### Best Practices
- SOLID principles in action
- Clean code and maintainability
- Comprehensive testing strategies
- Docker containerization for database
- Structured logging and error handling
