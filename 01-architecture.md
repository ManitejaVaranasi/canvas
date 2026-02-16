# System Architecture

# System Architecture

## High-Level Architecture

```mermaid
graph TB
    subgraph "Client Layer"
        Client[HTTP Client/Frontend]
        Swagger[Swagger UI]
    end
    
    subgraph "API Layer - ASP.NET Core 7.0"
        Program[Program.cs<br/>Application Bootstrap]
        CORS[CORS Middleware]
        
        subgraph "Controllers"
            StocksCtrl[StocksController<br/>/api/stocks]
            AnalysisCtrl[AnalysisController<br/>/api/analysis]
        end
    end
    
    subgraph "Service Layer"
        StockSvc[StockService<br/>IStockService]
        AnalysisSvc[AnalysisService<br/>IAnalysisService]
        CsvDataSvc[CsvDataService<br/>ICsvDataService]
    end
    
    subgraph "Data Layer"
        StockCtx[(StockContext<br/>EF Core DbContext)]
        CsvFile[(CSV File<br/>stocks.csv)]
    end
    
    subgraph "Models"
        DomainModels[Stock<br/>YearlyResult<br/>YearlyAnalysis]
        DTOs[StockDto<br/>StockImportDto<br/>StockStatistics]
    end
    
    Client --> StocksCtrl
    Client --> AnalysisCtrl
    Swagger --> StocksCtrl
    Swagger --> AnalysisCtrl
    
    Program --> CORS
    CORS --> StocksCtrl
    CORS --> AnalysisCtrl
    
    StocksCtrl --> StockSvc
    AnalysisCtrl --> AnalysisSvc
    
    StockSvc --> CsvDataSvc
    AnalysisSvc --> CsvDataSvc
    
    CsvDataSvc --> CsvFile
    StockCtx -.->|Configured but<br/>not used| CsvFile
    
    StocksCtrl --> DTOs
    AnalysisCtrl --> DTOs
    StockSvc --> DomainModels
    AnalysisSvc --> DomainModels
    CsvDataSvc --> DomainModels
    
    style StockCtx stroke-dasharray: 5 5
```

## Layered Architecture

```mermaid
graph TB
    subgraph "Presentation Layer"
        direction LR
        SC[StocksController]
        AC[AnalysisController]
    end
    
    subgraph "Business Logic Layer"
        direction LR
        SS[StockService]
        AS[AnalysisService]
    end
    
    subgraph "Data Access Layer"
        direction LR
        CDS[CsvDataService]
    end
    
    subgraph "Data Storage"
        direction LR
        CSV[stocks.csv]
    end
    
    SC --> SS
    AC --> AS
    SS --> CDS
    AS --> CDS
    CDS --> CSV
    
    style SC fill:#e1f5ff
    style AC fill:#e1f5ff
    style SS fill:#fff4e1
    style AS fill:#fff4e1
    style CDS fill:#e8f5e9
    style CSV fill:#f3e5f5
```

## Component Architecture

```mermaid
graph LR
    subgraph "Controllers Layer"
        direction TB
        SC[StocksController<br/>────────<br/>- GetStocks<br/>- GetStock<br/>- GetTickers<br/>- CreateStock<br/>- ImportStocks<br/>- ImportFromCsv<br/>- GetStatistics]
        
        AC[AnalysisController<br/>────────<br/>- GetYearlyAnalysis<br/>- GetTickerYearlyResult<br/>- GetMultiYearAnalysis]
    end
    
    subgraph "Services Layer"
        direction TB
        StockSvc[StockService<br/>────────<br/>IStockService]
        AnalysisSvc[AnalysisService<br/>────────<br/>IAnalysisService]
        CsvSvc[CsvDataService<br/>────────<br/>ICsvDataService]
    end
    
    subgraph "Domain Models"
        direction TB
        Stock[Stock<br/>────────<br/>Properties:<br/>Id, Ticker, Date<br/>Open, High, Low<br/>Close, Volume<br/>────────<br/>Calculated:<br/>DailyChange<br/>DailyChangePercent]
        
        Analysis[YearlyResult<br/>YearlyAnalysis<br/>────────<br/>Performance metrics<br/>and aggregations]
    end
    
    SC --> StockSvc
    AC --> AnalysisSvc
    StockSvc --> CsvSvc
    AnalysisSvc --> CsvSvc
    CsvSvc --> Stock
    AnalysisSvc --> Analysis
```

## Dependency Injection Container

```mermaid
graph TB
    subgraph "Program.cs - Service Registration"
        Builder[WebApplicationBuilder]
        Container[DI Container]
    end
    
    subgraph "Registered Services"
        Controllers[Controllers<br/>AddControllers]
        Swagger[Swagger/OpenAPI<br/>AddEndpointsApiExplorer<br/>AddSwaggerGen]
        CORS[CORS Policy<br/>AddCors]
        Logging[Logging<br/>Built-in ILogger]
        CSV[CsvDataService<br/>Singleton]
        Stock[StockService<br/>Scoped]
        Analysis[AnalysisService<br/>Scoped]
    end
    
    subgraph "Runtime Resolution"
        SC[StocksController]
        AC[AnalysisController]
    end
    
    Builder --> Container
    Container --> Controllers
    Container --> Swagger
    Container --> CORS
    Container --> Logging
    Container --> CSV
    Container --> Stock
    Container --> Analysis
    
    Container -.->|Inject| SC
    Container -.->|Inject| AC
    
    SC -.->|Requires| Stock
    SC -.->|Requires| Logging
    AC -.->|Requires| Analysis
    AC -.->|Requires| Logging
    Stock -.->|Requires| CSV
    Analysis -.->|Requires| CSV
```

## Data Flow Architecture

```mermaid
sequenceDiagram
    participant Client
    participant Controller
    participant Service
    participant CsvDataService
    participant FileSystem
    
    Client->>Controller: HTTP Request
    activate Controller
    
    Controller->>Service: Call business method
    activate Service
    
    Service->>CsvDataService: Request data operation
    activate CsvDataService
    
    CsvDataService->>CsvDataService: Acquire file lock
    CsvDataService->>FileSystem: Read/Write CSV
    activate FileSystem
    FileSystem-->>CsvDataService: Data
    deactivate FileSystem
    
    CsvDataService->>CsvDataService: Release file lock
    CsvDataService-->>Service: Domain objects
    deactivate CsvDataService
    
    Service->>Service: Business logic processing
    Service-->>Controller: Result
    deactivate Service
    
    Controller->>Controller: Map to DTO
    Controller-->>Client: HTTP Response (JSON)
    deactivate Controller
```

## Middleware Pipeline

```mermaid
graph LR
    Request[Incoming Request] --> Exception[Exception Handler]
    Exception --> HTTPS[HTTPS Redirection]
    HTTPS --> Static[Static Files]
    Static --> Routing[Routing]
    Routing --> CORS[CORS Middleware]
    CORS --> Auth[Authorization]
    Auth --> Endpoint[Endpoint Execution]
    Endpoint --> Response[Response]
    
    style Request fill:#e3f2fd
    style Response fill:#e8f5e9
    style Endpoint fill:#fff9c4
```

## Package Dependencies

```mermaid
graph TB
    subgraph "Application"
        API[StockAnalysis.API]
    end
    
    subgraph "ASP.NET Core Packages"
        AspNetCore[Microsoft.AspNetCore.OpenApi<br/>v7.0.10]
        Swagger[Swashbuckle.AspNetCore<br/>v6.5.0]
        CORS[Microsoft.AspNetCore.Cors<br/>v2.2.0]
    end
    
    subgraph "Data Packages"
        EFCore[Microsoft.EntityFrameworkCore.SqlServer<br/>v7.0.14]
        CsvHelper[CsvHelper<br/>v30.0.1]
    end
    
    API --> AspNetCore
    API --> Swagger
    API --> CORS
    API --> EFCore
    API --> CsvHelper
    
    style API fill:#1976d2,color:#fff
    style AspNetCore fill:#4caf50,color:#fff
    style Swagger fill:#4caf50,color:#fff
    style CORS fill:#4caf50,color:#fff
    style EFCore fill:#ff9800,color:#fff
    style CsvHelper fill:#9c27b0,color:#fff
```

## Interface Segregation

```mermaid
classDiagram
    class IStockService {
        <<interface>>
        +GetStocksAsync(ticker, startDate, endDate)
        +GetStockAsync(id)
        +CreateStockAsync(stock)
        +UpdateStockAsync(stock)
        +DeleteStockAsync(id)
        +GetTickersAsync()
        +BulkImportAsync(stocks)
        +GetStockStatisticsAsync(ticker, startDate, endDate)
    }
    
    class IAnalysisService {
        <<interface>>
        +GetYearlyAnalysisAsync(year)
        +GetTickerYearlyResultAsync(ticker, year)
        +GetMultiYearAnalysisAsync(startYear, endYear)
    }
    
    class ICsvDataService {
        <<interface>>
        +LoadStocksAsync(ticker, startDate, endDate)
        +GetStockByIdAsync(id)
        +SaveStockAsync(stock)
        +SaveStocksAsync(stocks)
        +DeleteStockAsync(id)
        +GetTickersAsync()
        +GetDataPath()
    }
    
    class StockService {
        -ICsvDataService _csvDataService
        -ILogger _logger
    }
    
    class AnalysisService {
        -ICsvDataService _csvDataService
        -ILogger _logger
    }
    
    class CsvDataService {
        -ILogger _logger
        -string _dataPath
        -object _fileLock
        -int _nextId
    }
    
    StockService ..|> IStockService
    AnalysisService ..|> IAnalysisService
    CsvDataService ..|> ICsvDataService
    
    StockService --> ICsvDataService
    AnalysisService --> ICsvDataService
```

## Cross-Cutting Concerns

```mermaid
graph TB
    subgraph "Application Core"
        Controllers[Controllers]
        Services[Services]
        Data[Data Access]
    end
    
    subgraph "Cross-Cutting Concerns"
        Logging[Logging<br/>ILogger&lt;T&gt;]
        ErrorHandling[Error Handling<br/>Try-Catch blocks]
        Threading[Thread Safety<br/>File locking]
        Validation[Input Validation<br/>Data Annotations]
    end
    
    Logging -.->|Inject| Controllers
    Logging -.->|Inject| Services
    Logging -.->|Inject| Data
    
    ErrorHandling -.->|Wrap| Controllers
    ErrorHandling -.->|Wrap| Services
    ErrorHandling -.->|Wrap| Data
    
    Threading -.->|Protect| Data
    Validation -.->|Validate| Controllers
    
    style Logging fill:#ffeb3b
    style ErrorHandling fill:#ff9800
    style Threading fill:#f44336
    style Validation fill:#4caf50
```

## Architecture Patterns Summary

| Pattern | Implementation | Purpose |
|---------|---------------|---------|
| **Layered Architecture** | Controllers → Services → Data Access | Separation of concerns |
| **Dependency Injection** | Constructor injection via DI container | Loose coupling, testability |
| **Repository Pattern** | CsvDataService abstracts file operations | Data access abstraction |
| **DTO Pattern** | Separate DTOs for API contracts | Decoupling API from domain |
| **Service Pattern** | Business logic in service layer | Reusable business operations |
| **Async/Await** | Asynchronous methods throughout | Non-blocking I/O operations |
| **Interface Segregation** | Small, focused interfaces | SOLID principles |
| **Singleton Pattern** | File lock object, data path | Shared state management |
