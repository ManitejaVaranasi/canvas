# Technical Flows

# Technical Flows

## Application Startup Flow

```mermaid
sequenceDiagram
    participant Main as Program.cs
    participant Builder as WebApplicationBuilder
    participant DI as DI Container
    participant Kestrel as Kestrel Server
    participant Middleware as Middleware Pipeline
    
    Main->>Builder: CreateBuilder(args)
    activate Builder
    
    Builder->>Builder: ConfigureKestrel<br/>ListenAnyIP(5001)
    
    Builder->>DI: AddControllers()
    Builder->>DI: AddEndpointsApiExplorer()
    Builder->>DI: AddSwaggerGen()
    Builder->>DI: AddCors("AllowFrontend")
    Builder->>DI: AddScoped<IStockService, StockService>()
    Builder->>DI: AddScoped<IAnalysisService, AnalysisService>()
    Builder->>DI: AddSingleton<ICsvDataService, CsvDataService>()
    
    Builder->>Main: Build()
    Main->>Middleware: app.UseSwagger()
    Main->>Middleware: app.UseSwaggerUI()
    Main->>Middleware: app.UseHttpsRedirection()
    Main->>Middleware: app.UseCors("AllowFrontend")
    Main->>Middleware: app.UseAuthorization()
    Main->>Middleware: app.MapControllers()
    
    Main->>Kestrel: app.Run()
    activate Kestrel
    Kestrel-->>Main: Server listening on port 5001
    deactivate Kestrel
    deactivate Builder
```

## Stock Data Query Flow

### GET /api/stocks (List Stocks with Filters)

```mermaid
sequenceDiagram
    participant Client
    participant StocksController
    participant StockService
    participant CsvDataService
    participant FileSystem
    
    Client->>StocksController: GET /api/stocks?ticker=AAPL&startDate=2020-01-01
    activate StocksController
    
    StocksController->>StocksController: Extract query parameters
    
    StocksController->>StockService: GetStocksAsync(ticker, startDate, endDate)
    activate StockService
    
    StockService->>CsvDataService: LoadStocksAsync(ticker, startDate, endDate)
    activate CsvDataService
    
    CsvDataService->>CsvDataService: lock(_fileLock)
    CsvDataService->>FileSystem: Check if stocks.csv exists
    
    alt File exists
        CsvDataService->>FileSystem: Open StreamReader
        CsvDataService->>CsvDataService: Create CsvReader
        CsvDataService->>CsvDataService: GetRecords<Stock>()
        CsvDataService->>CsvDataService: Apply filters:<br/>- ticker filter<br/>- startDate filter<br/>- endDate filter
        CsvDataService->>CsvDataService: OrderBy(Date)
    else File not exists
        CsvDataService->>CsvDataService: Return empty list
    end
    
    CsvDataService->>CsvDataService: unlock(_fileLock)
    CsvDataService-->>StockService: List<Stock>
    deactivate CsvDataService
    
    StockService-->>StocksController: IEnumerable<Stock>
    deactivate StockService
    
    StocksController->>StocksController: Map to StockDto objects<br/>Calculate DailyChange fields
    StocksController-->>Client: 200 OK + JSON array
    deactivate StocksController
```

## Stock Import Flow

### POST /api/stocks/import/csv (CSV File Upload)

```mermaid
sequenceDiagram
    participant Client
    participant StocksController
    participant CsvHelper
    participant StockService
    participant CsvDataService
    participant FileSystem
    
    Client->>StocksController: POST /api/stocks/import/csv<br/>Content-Type: multipart/form-data
    activate StocksController
    
    StocksController->>StocksController: Validate file not empty
    
    alt File is valid
        StocksController->>CsvHelper: Create CsvReader with config
        activate CsvHelper
        
        CsvHelper->>CsvHelper: Parse CSV to StockImportDto
        CsvHelper-->>StocksController: List<StockImportDto>
        deactivate CsvHelper
        
        StocksController->>StocksController: Map DTOs to Stock objects<br/>Ticker to uppercase
        
        StocksController->>StockService: BulkImportAsync(stocks)
        activate StockService
        
        StockService->>CsvDataService: SaveStocksAsync(stocks)
        activate CsvDataService
        
        CsvDataService->>CsvDataService: lock(_fileLock)
        CsvDataService->>FileSystem: Load existing stocks
        
        loop Each new stock
            CsvDataService->>CsvDataService: Assign Id = _nextId++
            CsvDataService->>CsvDataService: Normalize Ticker to uppercase
            CsvDataService->>CsvDataService: Add to stocks list
        end
        
        CsvDataService->>FileSystem: Write all stocks to CSV
        CsvDataService->>CsvDataService: unlock(_fileLock)
        
        CsvDataService-->>StockService: count
        deactivate CsvDataService
        
        StockService-->>StocksController: count
        deactivate StockService
        
        StocksController-->>Client: 200 OK<br/>{"message": "Successfully imported X records"}
    else File is empty
        StocksController-->>Client: 400 Bad Request<br/>"File is empty"
    end
    
    deactivate StocksController
```

## Yearly Analysis Flow

### GET /api/analysis/yearly/{year}

```mermaid
sequenceDiagram
    participant Client
    participant AnalysisController
    participant AnalysisService
    participant CsvDataService
    
    Client->>AnalysisController: GET /api/analysis/yearly/2020
    activate AnalysisController
    
    AnalysisController->>AnalysisController: Validate year (1900-current)
    
    alt Valid year
        AnalysisController->>AnalysisService: GetYearlyAnalysisAsync(2020)
        activate AnalysisService
        
        AnalysisService->>AnalysisService: startDate = Jan 1, 2020<br/>endDate = Dec 31, 2020
        
        AnalysisService->>CsvDataService: LoadStocksAsync(null, startDate, endDate)
        activate CsvDataService
        CsvDataService-->>AnalysisService: All stocks for 2020
        deactivate CsvDataService
        
        AnalysisService->>AnalysisService: Get distinct tickers
        
        loop For each ticker
            AnalysisService->>AnalysisService: CalculateYearlyResult(ticker, year)
            
            AnalysisService->>CsvDataService: LoadStocksAsync(ticker, startDate, endDate)
            activate CsvDataService
            CsvDataService-->>AnalysisService: Ticker stocks
            deactivate CsvDataService
            
            AnalysisService->>AnalysisService: OrderBy(Date)
            AnalysisService->>AnalysisService: firstStock = orderedStocks.First()
            AnalysisService->>AnalysisService: lastStock = orderedStocks.Last()
            
            AnalysisService->>AnalysisService: Calculate:<br/>- yearlyChange = lastClose - firstOpen<br/>- percentChange = (change/firstOpen)*100<br/>- totalVolume = Sum(volume)
            
            AnalysisService->>AnalysisService: Create YearlyResult
        end
        
        AnalysisService->>AnalysisService: Aggregate results:<br/>- GreatestPercentIncrease = Max(PercentChange)<br/>- GreatestPercentDecrease = Min(PercentChange)<br/>- GreatestTotalVolume = Max(TotalVolume)
        
        AnalysisService-->>AnalysisController: YearlyAnalysis object
        deactivate AnalysisService
        
        AnalysisController-->>Client: 200 OK + JSON
    else Invalid year
        AnalysisController-->>Client: 400 Bad Request<br/>"Invalid year"
    end
    
    deactivate AnalysisController
```

## Multi-Year Analysis Flow

### GET /api/analysis/multi-year?startYear=2018&endYear=2020

```mermaid
sequenceDiagram
    participant Client
    participant AnalysisController
    participant AnalysisService
    
    Client->>AnalysisController: GET /api/analysis/multi-year?startYear=2018&endYear=2020
    activate AnalysisController
    
    AnalysisController->>AnalysisController: Validate year range
    
    alt Valid range
        AnalysisController->>AnalysisService: GetMultiYearAnalysisAsync(2018, 2020)
        activate AnalysisService
        
        AnalysisService->>AnalysisService: Create empty analyses list
        
        loop year = 2018 to 2020
            AnalysisService->>AnalysisService: GetYearlyAnalysisAsync(year)
            Note over AnalysisService: Follows yearly analysis flow<br/>for each year
            AnalysisService->>AnalysisService: Add analysis to list
        end
        
        AnalysisService-->>AnalysisController: List<YearlyAnalysis>
        deactivate AnalysisService
        
        AnalysisController-->>Client: 200 OK + JSON array
    else Invalid range
        AnalysisController-->>Client: 400 Bad Request<br/>"Invalid year range"
    end
    
    deactivate AnalysisController
```

## Statistics Calculation Flow

### GET /api/stocks/{ticker}/statistics?startDate=X&endDate=Y

```mermaid
sequenceDiagram
    participant Client
    participant StocksController
    participant StockService
    participant CsvDataService
    
    Client->>StocksController: GET /api/stocks/AAPL/statistics?startDate=2020-01-01&endDate=2020-12-31
    activate StocksController
    
    StocksController->>StockService: GetStockStatisticsAsync(ticker, startDate, endDate)
    activate StockService
    
    StockService->>CsvDataService: LoadStocksAsync(AAPL, startDate, endDate)
    activate CsvDataService
    CsvDataService-->>StockService: List<Stock>
    deactivate CsvDataService
    
    alt Stocks found
        StockService->>StockService: OrderBy(Date)
        StockService->>StockService: firstStock = orderedStocks.First()
        StockService->>StockService: lastStock = orderedStocks.Last()
        
        StockService->>StockService: Calculate:<br/>- StartPrice = firstStock.Open<br/>- EndPrice = lastStock.Close<br/>- HighestPrice = Max(High)<br/>- LowestPrice = Min(Low)<br/>- AverageVolume = Avg(Volume)<br/>- TotalVolume = Sum(Volume)<br/>- PercentageChange = ((End-Start)/Start)*100
        
        StockService->>StockService: Create StockStatistics object
        StockService-->>StocksController: StockStatistics
        StocksController-->>Client: 200 OK + JSON
    else No stocks found
        StockService-->>StocksController: null
        StocksController-->>Client: 404 Not Found<br/>"No data found for ticker..."
    end
    
    deactivate StockService
    deactivate StocksController
```

## Error Handling Flow

```mermaid
graph TB
    Request[HTTP Request] --> Controller[Controller Action]
    
    Controller --> Try{Try Block}
    
    Try -->|Success| Service[Service Call]
    Service -->|Success| Response[Return 200 OK]
    
    Try -->|Exception| Catch[Catch Block]
    
    Catch --> LogError[Logger.LogError<br/>with exception details]
    LogError --> Return500[Return 500 Internal Server Error]
    
    Service -->|Business Logic Error| NotFound[Return 404 Not Found]
    Service -->|Validation Error| BadRequest[Return 400 Bad Request]
    
    style Try fill:#4caf50
    style Catch fill:#f44336,color:#fff
    style LogError fill:#ff9800
    style Return500 fill:#f44336,color:#fff
```

## CSV File Locking Mechanism

```mermaid
sequenceDiagram
    participant Thread1 as Request 1
    participant Thread2 as Request 2
    participant Thread3 as Request 3
    participant Lock as _fileLock Object
    participant CSV as CSV File
    
    par Concurrent Requests
        Thread1->>Lock: Attempt lock
        Thread2->>Lock: Attempt lock
        Thread3->>Lock: Attempt lock
    end
    
    Lock-->>Thread1: Lock acquired ✓
    activate Thread1
    Lock-->>Thread2: Blocked (waiting)
    Lock-->>Thread3: Blocked (waiting)
    
    Thread1->>CSV: Read/Write operations
    CSV-->>Thread1: Complete
    Thread1->>Lock: Release lock
    deactivate Thread1
    
    Lock-->>Thread2: Lock acquired ✓
    activate Thread2
    Lock-->>Thread3: Blocked (waiting)
    
    Thread2->>CSV: Read/Write operations
    CSV-->>Thread2: Complete
    Thread2->>Lock: Release lock
    deactivate Thread2
    
    Lock-->>Thread3: Lock acquired ✓
    activate Thread3
    
    Thread3->>CSV: Read/Write operations
    CSV-->>Thread3: Complete
    Thread3->>Lock: Release lock
    deactivate Thread3
```

## CORS Request Flow

```mermaid
sequenceDiagram
    participant Browser as Browser<br/>(localhost:3000)
    participant API as ASP.NET API<br/>(localhost:5001)
    
    Note over Browser,API: Preflight Request (OPTIONS)
    
    Browser->>API: OPTIONS /api/stocks<br/>Origin: http://localhost:3000<br/>Access-Control-Request-Method: GET
    
    API->>API: CORS Middleware checks policy
    API->>API: Origin matches "AllowFrontend" policy
    
    API-->>Browser: 200 OK<br/>Access-Control-Allow-Origin: http://localhost:3000<br/>Access-Control-Allow-Methods: GET, POST, ...
    
    Note over Browser,API: Actual Request
    
    Browser->>API: GET /api/stocks<br/>Origin: http://localhost:3000
    
    API->>API: Process request
    API-->>Browser: 200 OK + Data<br/>Access-Control-Allow-Origin: http://localhost:3000
```

## Data Transformation Pipeline

```mermaid
graph LR
    subgraph "Input Stage"
        CSV[CSV Upload]
        JSON[JSON Body]
    end
    
    subgraph "Parsing"
        CsvParser[CsvHelper Parser]
        JsonParser[JSON Deserializer]
    end
    
    subgraph "DTO Layer"
        ImportDto[StockImportDto]
    end
    
    subgraph "Domain Layer"
        Domain[Stock Entity]
        Calc[Calculate Fields]
    end
    
    subgraph "Storage"
        Write[Write to CSV]
    end
    
    subgraph "Response"
        Map[Map to StockDto]
        Serialize[JSON Serializer]
        Response[HTTP Response]
    end
    
    CSV --> CsvParser
    JSON --> JsonParser
    
    CsvParser --> ImportDto
    JsonParser --> ImportDto
    
    ImportDto --> Domain
    Domain --> Calc
    Calc --> Write
    
    Write --> Map
    Map --> Serialize
    Serialize --> Response
```

## Dependency Resolution Flow

```mermaid
graph TB
    Request[HTTP Request] --> Routing[Routing Middleware]
    Routing --> ControllerActivator[Controller Activator]
    
    ControllerActivator --> DIContainer{DI Container}
    
    DIContainer -->|Resolve| StocksController
    
    StocksController -->|Requires| IStockService
    DIContainer -->|Create Scoped| StockService
    
    StockService -->|Requires| ICsvDataService
    DIContainer -->|Get Singleton| CsvDataService
    
    StockService -->|Requires| ILogger
    DIContainer -->|Inject| LoggerStockService[ILogger&lt;StockService&gt;]
    
    CsvDataService -->|Requires| IWebHostEnvironment
    DIContainer -->|Inject| WebHostEnv
    
    CsvDataService -->|Requires| ILogger
    DIContainer -->|Inject| LoggerCsv[ILogger&lt;CsvDataService&gt;]
    
    StocksController --> Execute[Execute Action]
    
    style DIContainer fill:#ff9800
    style StocksController fill:#4caf50
    style StockService fill:#2196f3
    style CsvDataService fill:#9c27b0,color:#fff
```

## Logging Flow

```mermaid
sequenceDiagram
    participant Controller
    participant Logger as ILogger&lt;Controller&gt;
    participant Service
    participant SvcLogger as ILogger&lt;Service&gt;
    participant Console
    
    Controller->>Controller: Action method called
    
    alt Success Path
        Controller->>Service: Call service method
        Service->>Service: Process business logic
        Service-->>Controller: Return result
        Controller-->>Controller: Return 200 OK
    else Error Path
        Controller->>Service: Call service method
        Service->>Service: Exception occurs
        Service-->>Controller: Throw exception
        
        Controller->>Logger: LogError(ex, "Error message", params)
        Logger->>Console: Write error to console/file
        
        Controller-->>Controller: Return 500 Internal Server Error
    end
    
    Note over Logger,SvcLogger: Log Levels: Information, Warning, Error
```

## Request/Response Lifecycle

```mermaid
stateDiagram-v2
    [*] --> ReceiveRequest: HTTP Request
    
    ReceiveRequest --> Routing
    Routing --> CORSCheck: CORS Middleware
    
    CORSCheck --> Authorized: Check Origin
    Authorized --> ControllerAction: Resolve & Invoke
    
    ControllerAction --> ValidateInput: Parameter Binding
    
    ValidateInput --> CallService: Valid
    ValidateInput --> BadRequest: Invalid
    
    CallService --> ServiceLogic: Dependency Injected
    ServiceLogic --> DataAccess: CsvDataService
    
    DataAccess --> FileOperation: Acquire Lock
    FileOperation --> ProcessData: Read/Write CSV
    ProcessData --> ReleaseLock
    
    ReleaseLock --> TransformData: Map to DTO
    TransformData --> Success: 200 OK
    
    Success --> [*]: Return Response
    BadRequest --> [*]: 400 Response
    
    state ServiceLogic {
        [*] --> TryBlock
        TryBlock --> CatchBlock: Exception
        CatchBlock --> LogError
        LogError --> ServerError: 500
        ServerError --> [*]
    }
```

## Summary of Key Technical Patterns

| Flow | Pattern | Key Points |
|------|---------|-----------|
| **Startup** | Builder pattern | Services registered in DI container |
| **Request** | Middleware pipeline | CORS → Authorization → Endpoint |
| **Data Access** | Lock-based synchronization | Thread-safe file operations |
| **Error Handling** | Try-catch with logging | Graceful error responses |
| **Data Transformation** | DTO mapping | Separation of concerns |
| **Dependency Resolution** | Constructor injection | Automatic by DI container |
| **Analysis** | Aggregation pipeline | Multi-pass data processing |
| **Import** | Streaming + bulk insert | Efficient CSV parsing |
