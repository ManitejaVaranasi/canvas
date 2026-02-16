# Executive Summary

# Executive Summary

## Project Overview

**StockAnalysis.API** is a RESTful web API built with ASP.NET Core 7.0 that provides stock market data analysis capabilities. The application enables users to import, store, query, and analyze historical stock data with a focus on yearly performance metrics and statistical analysis.

## Key Metrics

| Metric | Value |
|--------|-------|
| **Total Lines of Code** | ~891 LOC |
| **Primary Language** | C# (.NET 7.0) |
| **Controllers** | 2 (StocksController, AnalysisController) |
| **Service Classes** | 3 (StockService, AnalysisService, CsvDataService) |
| **Data Models** | 5 (Stock, StockDto, StockImportDto, StockStatistics, YearlyResult) |
| **API Endpoints** | 9 REST endpoints |
| **Architecture Pattern** | Layered (MVC + Services) |

## Technology Stack

### Backend Framework
- **ASP.NET Core 7.0** - Web API framework
- **.NET 7.0** - Runtime platform
- **C# 11** - Programming language

### Key Dependencies
| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.AspNetCore.OpenApi | 7.0.10 | OpenAPI/Swagger documentation |
| Swashbuckle.AspNetCore | 6.5.0 | Swagger UI integration |
| Microsoft.EntityFrameworkCore.SqlServer | 7.0.14 | EF Core (configured but not actively used) |
| CsvHelper | 30.0.1 | CSV file parsing and generation |
| Microsoft.AspNetCore.Cors | 2.2.0 | Cross-Origin Resource Sharing |

### Data Storage
- **CSV Files** - Primary data persistence mechanism
- **Entity Framework Core** - ORM framework (configured for future SQL Server support)
- **In-Memory Processing** - File-based data access with thread-safe locking

### Development Tools
- **Swagger/OpenAPI** - API documentation and testing
- **IIS Express** - Local development server
- **Kestrel** - Production-ready web server

## Core Capabilities

### 1. Stock Data Management
- Import stock data via JSON or CSV upload
- Query stocks by ticker symbol and date range
- Retrieve individual stock records
- List all available ticker symbols
- Calculate daily price changes and percentages

### 2. Statistical Analysis
- Generate stock statistics for specific date ranges
- Calculate opening/closing prices, highs, lows
- Compute average and total trading volumes
- Calculate percentage changes over periods

### 3. Yearly Performance Analysis
- Analyze yearly performance across all stocks
- Identify greatest percentage increases/decreases
- Find highest trading volume stocks
- Multi-year comparative analysis (2018-2020+)
- Per-ticker yearly results

## API Endpoints Summary

### Stock Management (`/api/stocks`)
- `GET /api/stocks` - List stocks with optional filters
- `GET /api/stocks/{id}` - Get specific stock by ID
- `GET /api/stocks/tickers` - List all ticker symbols
- `POST /api/stocks` - Create single stock record
- `POST /api/stocks/import` - Bulk import from JSON
- `POST /api/stocks/import/csv` - Import from CSV file
- `GET /api/stocks/{ticker}/statistics` - Get statistics for ticker

### Analysis (`/api/analysis`)
- `GET /api/analysis/yearly/{year}` - Yearly analysis for all stocks
- `GET /api/analysis/ticker/{ticker}/year/{year}` - Ticker-specific yearly results
- `GET /api/analysis/multi-year?startYear=X&endYear=Y` - Multi-year analysis

## Architecture Highlights

### Design Patterns
- **Dependency Injection** - Constructor-based DI throughout
- **Repository Pattern** - Abstracted through service interfaces
- **DTO Pattern** - Separate DTOs for data transfer and domain models
- **Async/Await** - Full asynchronous operation support

### Key Features
- **Thread-Safe File Operations** - Lock-based synchronization for CSV access
- **RESTful Design** - Standard HTTP methods and status codes
- **CORS Support** - Configured for frontend integration (localhost:3000)
- **Comprehensive Logging** - ILogger integration across all layers
- **Error Handling** - Try-catch blocks with appropriate HTTP responses

## Deployment Configuration

### Development Environment
- **HTTP Port**: 5001
- **HTTPS Port**: 7001
- **Swagger UI**: Available at `/swagger`
- **CORS**: Allowed origin - http://localhost:3000

### Production Considerations
- Kestrel server configured to listen on port 5001
- Connection string configured for SQL Server (stocks.db)
- Environment-specific settings via appsettings.json

## Project Structure

```
StockAnalysis.API/
├── Controllers/          # API endpoints (2 controllers)
├── Services/            # Business logic (3 services)
├── Models/              # Data models and DTOs
├── Data/                # EF Core DbContext
├── Properties/          # Launch settings
├── Program.cs           # Application entry point
└── appsettings.json    # Configuration
```

## Use Cases

1. **Portfolio Analysis** - Track and analyze stock performance over time
2. **Historical Data Import** - Bulk import historical stock data from CSV files
3. **Performance Comparison** - Compare yearly performance across multiple stocks
4. **Investment Research** - Query statistics and trends for specific tickers
5. **Data Export** - API enables external systems to consume stock data
