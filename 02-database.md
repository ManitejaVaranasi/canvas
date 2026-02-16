# Database & Data Structure

# Database & Data Architecture

## Data Storage Overview

The application uses a **CSV file-based storage system** as its primary data persistence mechanism. While Entity Framework Core is configured in the project, it is not actively used in the current implementation.

```mermaid
graph TB
    subgraph "Data Storage Strategy"
        CSV[CSV File Storage<br/>stocks.csv<br/>✅ ACTIVE]
        EF[(Entity Framework Core<br/>StockContext<br/>⚠️ CONFIGURED BUT UNUSED)]
    end
    
    subgraph "Data Access Layer"
        CsvDataService[CsvDataService<br/>File-based operations]
    end
    
    subgraph "Application"
        Services[Business Services]
        Controllers[API Controllers]
    end
    
    Controllers --> Services
    Services --> CsvDataService
    CsvDataService --> CSV
    CsvDataService -.->|Not Used| EF
    
    style CSV fill:#4caf50,color:#fff
    style EF fill:#ff9800,color:#fff,stroke-dasharray: 5 5
```

## Data Model - Entity Relationship

```mermaid
erDiagram
    STOCK {
        int Id PK "Auto-generated ID"
        string Ticker "Stock symbol (max 10 chars)"
        DateTime Date "Trading date"
        decimal Open "Opening price (18,2)"
        decimal High "Highest price (18,2)"
        decimal Low "Lowest price (18,2)"
        decimal Close "Closing price (18,2)"
        long Volume "Trading volume"
        decimal DailyChange "Calculated: Close - Open"
        decimal DailyChangePercent "Calculated: (Change/Open)*100"
    }
    
    STOCK ||--o{ YEARLY_RESULT : "aggregated_into"
    
    YEARLY_RESULT {
        string Ticker "Stock symbol"
        decimal YearlyChange "Close - Open for year"
        decimal PercentChange "Percentage change"
        decimal TotalVolume "Sum of volume"
    }
    
    YEARLY_RESULT }o--|| YEARLY_ANALYSIS : "part_of"
    
    YEARLY_ANALYSIS {
        int Year "Analysis year"
        List YearlyResults "All ticker results"
        YearlyResult GreatestPercentIncrease "Top gainer"
        YearlyResult GreatestPercentDecrease "Top loser"
        YearlyResult GreatestTotalVolume "Highest volume"
    }
    
    STOCK ||--o{ STOCK_STATISTICS : "summarized_as"
    
    STOCK_STATISTICS {
        string Ticker "Stock symbol"
        DateTime StartDate "Period start"
        DateTime EndDate "Period end"
        decimal StartPrice "Opening price"
        decimal EndPrice "Closing price"
        decimal HighestPrice "Max high"
        decimal LowestPrice "Min low"
        decimal AverageVolume "Avg volume"
        long TotalVolume "Sum volume"
        decimal PercentageChange "Period % change"
    }
```

## Domain Model Structure

```mermaid
classDiagram
    class Stock {
        +int Id
        +string Ticker
        +DateTime Date
        +decimal Open
        +decimal High
        +decimal Low
        +decimal Close
        +long Volume
        +decimal DailyChange
        +decimal DailyChangePercent
    }
    
    class StockDto {
        +int Id
        +string Ticker
        +DateTime Date
        +decimal Open
        +decimal High
        +decimal Low
        +decimal Close
        +long Volume
        +decimal? DailyChange
        +decimal? DailyChangePercent
    }
    
    class StockImportDto {
        +string Ticker
        +DateTime Date
        +decimal Open
        +decimal High
        +decimal Low
        +decimal Close
        +long Volume
    }
    
    class StockStatistics {
        +string Ticker
        +DateTime StartDate
        +DateTime EndDate
        +decimal StartPrice
        +decimal EndPrice
        +decimal HighestPrice
        +decimal LowestPrice
        +decimal AverageVolume
        +long TotalVolume
        +decimal PercentageChange
    }
    
    class YearlyResult {
        +string Ticker
        +decimal YearlyChange
        +decimal PercentChange
        +decimal TotalVolume
    }
    
    class YearlyAnalysis {
        +int Year
        +List~YearlyResult~ Results
        +YearlyResult GreatestPercentIncrease
        +YearlyResult GreatestPercentDecrease
        +YearlyResult GreatestTotalVolume
    }
    
    Stock --> StockDto : maps_to
    StockImportDto --> Stock : converts_to
    Stock --> StockStatistics : aggregates_to
    Stock --> YearlyResult : aggregates_to
    YearlyResult --> YearlyAnalysis : composes
```

## CSV File Structure

### File Location
```
Data/stocks.csv
```

### File Format
```csv
Id,Ticker,Date,Open,High,Low,Close,Volume
1,AAPL,2020-01-02,74.06,75.15,73.80,75.09,135480400
2,AAPL,2020-01-03,74.29,75.14,74.12,74.36,146322800
3,MSFT,2020-01-02,160.62,161.39,158.08,160.62,22622100
```

### Field Specifications

| Field | Type | Constraints | Description |
|-------|------|-------------|-------------|
| **Id** | int | Primary Key, Auto-increment | Unique record identifier |
| **Ticker** | string | Required, Max 10 chars, Uppercase | Stock symbol (e.g., AAPL, MSFT) |
| **Date** | DateTime | Required | Trading date |
| **Open** | decimal | Precision(18,2) | Opening price |
| **High** | decimal | Precision(18,2) | Highest price during day |
| **Low** | decimal | Precision(18,2) | Lowest price during day |
| **Close** | decimal | Precision(18,2) | Closing price |
| **Volume** | long | Required | Number of shares traded |

### Calculated Fields (Not in CSV)
- **DailyChange** = Close - Open
- **DailyChangePercent** = (DailyChange / Open) × 100

## Data Access Patterns

```mermaid
sequenceDiagram
    participant Service
    participant CsvDataService
    participant FileLock
    participant FileSystem
    participant CsvReader
    
    Service->>CsvDataService: LoadStocksAsync(filters)
    activate CsvDataService
    
    CsvDataService->>FileLock: lock(_fileLock)
    activate FileLock
    
    CsvDataService->>FileSystem: Check file exists
    FileSystem-->>CsvDataService: True
    
    CsvDataService->>CsvReader: new CsvReader(StreamReader)
    activate CsvReader
    
    CsvReader->>FileSystem: Read CSV
    FileSystem-->>CsvReader: Raw data
    
    CsvReader->>CsvReader: Parse & map to Stock objects
    CsvReader-->>CsvDataService: List<Stock>
    deactivate CsvReader
    
    CsvDataService->>CsvDataService: Apply filters (ticker, dates)
    CsvDataService->>CsvDataService: Order by Date
    
    CsvDataService->>FileLock: unlock
    deactivate FileLock
    
    CsvDataService-->>Service: Filtered List<Stock>
    deactivate CsvDataService
```

## Thread-Safe File Operations

```mermaid
graph TB
    subgraph "Thread Safety Mechanism"
        Lock[object _fileLock<br/>Singleton instance]
    end
    
    subgraph "Concurrent Requests"
        R1[Request 1<br/>GET /api/stocks]
        R2[Request 2<br/>POST /api/stocks/import]
        R3[Request 3<br/>GET /api/analysis/yearly/2020]
    end
    
    subgraph "Synchronized Access"
        Queue[Request Queue]
        CsvOp[CSV Operation<br/>Read or Write]
    end
    
    R1 --> Queue
    R2 --> Queue
    R3 --> Queue
    
    Queue --> Lock
    Lock -->|Acquire| CsvOp
    CsvOp -->|Release| Lock
    
    style Lock fill:#f44336,color:#fff
    style Queue fill:#ff9800,color:#fff
    style CsvOp fill:#4caf50,color:#fff
```

## Entity Framework Core Configuration (Unused)

```mermaid
classDiagram
    class StockContext {
        <<DbContext>>
        +DbSet~Stock~ Stocks
        #OnModelCreating(ModelBuilder)
    }
    
    class ModelConfiguration {
        <<fluent API>>
        +HasKey(Id)
        +Property Ticker Required MaxLength(10)
        +Property Date Required
        +Property Open/High/Low/Close Precision(18,2)
        +Property Volume Required
        +HasIndex(Ticker)
        +HasIndex(Date)
        +HasIndex(Ticker, Date) Unique
    }
    
    StockContext --> ModelConfiguration : configures
    
    note for StockContext "Configured but not actively used\nCSV storage is primary mechanism"
```

## Data Indexing Strategy

### CSV File (Current Implementation)
```mermaid
graph LR
    subgraph "In-Memory Operations"
        Load[Load All Records]
        Filter[LINQ Filtering]
        Sort[Order By Date]
    end
    
    Request[API Request] --> Load
    Load --> Filter
    Filter --> Sort
    Sort --> Response[Filtered Results]
    
    style Load fill:#ff9800
    style Filter fill:#ff9800
    style Sort fill:#ff9800
```

**Performance Characteristics:**
- ⚠️ Full file scan on every query
- ⚠️ No persistent indexes
- ✅ Simple implementation
- ⚠️ Limited scalability for large datasets

### Entity Framework Indexes (If Activated)
```mermaid
graph TB
    subgraph "Configured Indexes"
        I1[Index: Ticker]
        I2[Index: Date]
        I3[Unique Index:<br/>Ticker + Date]
    end
    
    subgraph "Query Optimization"
        Q1[Filter by Ticker] --> I1
        Q2[Filter by Date Range] --> I2
        Q3[Prevent Duplicates] --> I3
    end
    
    style I1 fill:#4caf50
    style I2 fill:#4caf50
    style I3 fill:#4caf50
```

## Data Validation

```mermaid
graph TB
    subgraph "Input Validation"
        Controller[Controller Level]
        Model[Model Annotations]
        Service[Service Level]
    end
    
    subgraph "Validation Rules"
        V1[Ticker: Required, Max 10 chars]
        V2[Date: Required, Valid DateTime]
        V3[Prices: Decimal 18,2]
        V4[Volume: Required, Long]
        V5[Year: 1900 - Current]
    end
    
    Controller --> V1
    Controller --> V5
    Model --> V1
    Model --> V2
    Model --> V3
    Model --> V4
    Service --> V5
    
    style V1 fill:#2196f3
    style V2 fill:#2196f3
    style V3 fill:#2196f3
    style V4 fill:#2196f3
    style V5 fill:#2196f3
```

## Data Transformation Flow

```mermaid
graph LR
    subgraph "Import Path"
        CSV[CSV File Upload]
        JSON[JSON Import]
        Single[Single Record POST]
    end
    
    subgraph "Transformation"
        DTO[StockImportDto]
        Domain[Stock Domain Model]
        Calc[Calculate Fields]
    end
    
    subgraph "Storage"
        File[CSV File]
    end
    
    subgraph "Export Path"
        Query[Stock Query]
        Map[Map to StockDto]
        Response[JSON Response]
    end
    
    CSV --> DTO
    JSON --> DTO
    Single --> DTO
    
    DTO --> Domain
    Domain --> Calc
    Calc --> File
    
    File --> Query
    Query --> Map
    Map --> Response
```

## Data Migration Considerations

### Current State
- **Storage**: CSV files in `Data/` folder
- **Concurrency**: File-level locking
- **Scalability**: Limited to file system performance

### Future EF Core Migration Path
```mermaid
graph TB
    subgraph "Current Architecture"
        CSV1[CSV Storage]
        CsvSvc1[CsvDataService]
    end
    
    subgraph "Migration Phase"
        Dual[Dual Write<br/>CSV + Database]
        Sync[Data Synchronization]
    end
    
    subgraph "Target Architecture"
        DB[SQL Server Database]
        EFRepo[EF Core Repository]
    end
    
    CSV1 --> Dual
    CsvSvc1 --> Dual
    Dual --> Sync
    Sync --> DB
    Sync --> EFRepo
    
    style Dual fill:#ff9800
    style Sync fill:#ff9800
    style DB fill:#4caf50
    style EFRepo fill:#4caf50
```

## Data Volume & Performance

### Current Capacity Analysis

| Metric | Estimate | Notes |
|--------|----------|-------|
| **Records per ticker per year** | ~252 | Trading days |
| **Small dataset** | 10 tickers × 3 years | ~7,500 records |
| **Medium dataset** | 100 tickers × 5 years | ~126,000 records |
| **Large dataset** | 500 tickers × 10 years | ~1,260,000 records |

### Performance Bottlenecks

```mermaid
graph TB
    Issue1[Full File Scan<br/>Every Query]
    Issue2[No Persistent Indexes]
    Issue3[Single-threaded<br/>File Access]
    Issue4[In-Memory Processing<br/>All Records]
    
    Impact1[Slow Queries]
    Impact2[High Memory Usage]
    Impact3[Poor Concurrency]
    
    Issue1 --> Impact1
    Issue2 --> Impact1
    Issue3 --> Impact3
    Issue4 --> Impact2
    
    style Issue1 fill:#f44336,color:#fff
    style Issue2 fill:#f44336,color:#fff
    style Issue3 fill:#f44336,color:#fff
    style Issue4 fill:#f44336,color:#fff
```

## Summary

| Aspect | Current Implementation | Recommendation |
|--------|----------------------|----------------|
| **Storage** | CSV files | ✅ Simple, works for small/medium datasets |
| **Scalability** | Limited | ⚠️ Consider EF Core for >100K records |
| **Concurrency** | File locking | ⚠️ Database would improve throughput |
| **Query Performance** | Full scan | ⚠️ Database indexes needed for growth |
| **Data Integrity** | Application-level | ⚠️ Database constraints more robust |
| **Backup/Recovery** | File copy | ✅ Simple but EF migrations better |
