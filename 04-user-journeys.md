# User Journeys

# User Journeys

## Overview

This document outlines the key user journeys and interaction patterns for the StockAnalysis.API. The API serves data analysts, developers, and financial applications that need to manage and analyze stock market data.

## Primary User Personas

### 1. Data Analyst
**Goals:** Import historical stock data, analyze trends, generate reports
**Technical Level:** Medium - Familiar with REST APIs and data analysis tools

### 2. Frontend Developer
**Goals:** Integrate stock data into web/mobile applications
**Technical Level:** High - Experienced with API consumption and JavaScript/TypeScript

### 3. Financial Application
**Goals:** Automated data collection and analysis
**Technical Level:** High - System-to-system integration

## Journey 1: Initial Data Import

### Scenario: Analyst Imports Historical Stock Data from CSV

```mermaid
journey
    title Import Historical Stock Data
    section Prepare Data
        Collect stock data: 5: Analyst
        Format as CSV: 4: Analyst
        Validate format: 4: Analyst
    section Import via API
        Open Swagger UI: 5: Analyst
        Navigate to import endpoint: 5: Analyst
        Upload CSV file: 5: Analyst
        Receive confirmation: 5: Analyst
    section Verify Import
        Query imported stocks: 5: Analyst
        Check record count: 5: Analyst
        Validate data accuracy: 4: Analyst
```

### Detailed Flow

```mermaid
sequenceDiagram
    actor Analyst
    participant Browser
    participant Swagger as Swagger UI
    participant API as StockAnalysis.API
    participant Storage as CSV Storage
    
    Analyst->>Browser: Navigate to http://localhost:5001/swagger
    Browser->>Swagger: Load Swagger UI
    
    Analyst->>Swagger: Expand POST /api/stocks/import/csv
    Analyst->>Swagger: Click "Try it out"
    Analyst->>Swagger: Select CSV file (stocks_2020.csv)
    Analyst->>Swagger: Click "Execute"
    
    Swagger->>API: POST /api/stocks/import/csv<br/>multipart/form-data
    activate API
    
    API->>API: Validate file format
    API->>API: Parse CSV records
    API->>API: Transform to Stock entities
    API->>Storage: Save 2,520 records
    
    API-->>Swagger: 200 OK<br/>{"message": "Successfully imported 2,520 records"}
    deactivate API
    
    Swagger-->>Analyst: Display success message
    
    Note over Analyst: Verify import
    
    Analyst->>Swagger: Expand GET /api/stocks
    Analyst->>Swagger: Add filter: ticker=AAPL
    Analyst->>Swagger: Execute
    
    Swagger->>API: GET /api/stocks?ticker=AAPL
    API-->>Swagger: 200 OK + Stock array
    Swagger-->>Analyst: Display 252 AAPL records
```

### Success Criteria
- ✅ CSV file successfully parsed
- ✅ All records imported without errors
- ✅ Confirmation message shows correct count
- ✅ Data queryable via GET endpoints

### Error Scenarios
- ❌ Invalid CSV format → 400 Bad Request
- ❌ Empty file → 400 Bad Request  
- ❌ Duplicate records → Imported (no unique constraint in CSV mode)

## Journey 2: Query Stock Data

### Scenario: Developer Retrieves Stock Data for Frontend Application

```mermaid
journey
    title Query Stock Data for Dashboard
    section Authentication
        No auth required: 5: Developer
    section Query Data
        Fetch all tickers: 5: Developer
        Select ticker (AAPL): 5: Developer
        Query with date range: 5: Developer
        Receive filtered data: 5: Developer
    section Process Response
        Parse JSON response: 5: Developer
        Transform for charts: 4: Developer
        Display in UI: 5: Developer
```

### Detailed Flow

```mermaid
sequenceDiagram
    actor Developer
    participant App as Frontend App<br/>(React/Vue/Angular)
    participant API as StockAnalysis.API
    
    Note over Developer,API: Step 1: Get Available Tickers
    
    Developer->>App: Load dashboard component
    App->>API: GET /api/stocks/tickers
    activate API
    API-->>App: 200 OK<br/>["AAPL", "MSFT", "GOOGL", ...]
    deactivate API
    
    App->>App: Populate dropdown with tickers
    App-->>Developer: Display ticker selector
    
    Note over Developer,API: Step 2: Select Ticker & Date Range
    
    Developer->>App: Select "AAPL"
    Developer->>App: Select date range:<br/>2020-01-01 to 2020-12-31
    Developer->>App: Click "Load Data"
    
    App->>API: GET /api/stocks?ticker=AAPL&startDate=2020-01-01&endDate=2020-12-31
    activate API
    
    API->>API: Load and filter stocks
    API-->>App: 200 OK + JSON array [252 records]
    deactivate API
    
    Note over Developer,API: Step 3: Process & Display
    
    App->>App: Transform data for chart library
    App->>App: Calculate additional metrics
    App->>App: Render line chart
    App-->>Developer: Display stock price chart
    
    Note over Developer,API: Step 4: Get Statistics
    
    Developer->>App: Click "View Statistics"
    App->>API: GET /api/stocks/AAPL/statistics?startDate=2020-01-01&endDate=2020-12-31
    activate API
    API-->>App: 200 OK + StockStatistics object
    deactivate API
    
    App-->>Developer: Display statistics panel
```

### API Request Examples

```javascript
// Step 1: Get all tickers
fetch('http://localhost:5001/api/stocks/tickers')
  .then(response => response.json())
  .then(tickers => console.log(tickers));
// ["AAPL", "MSFT", "GOOGL", ...]

// Step 2: Query stocks with filters
fetch('http://localhost:5001/api/stocks?ticker=AAPL&startDate=2020-01-01&endDate=2020-12-31')
  .then(response => response.json())
  .then(stocks => {
    // stocks = [{ id, ticker, date, open, high, low, close, volume, dailyChange, dailyChangePercent }]
  });

// Step 3: Get statistics
fetch('http://localhost:5001/api/stocks/AAPL/statistics?startDate=2020-01-01&endDate=2020-12-31')
  .then(response => response.json())
  .then(stats => {
    // stats = { ticker, startDate, endDate, startPrice, endPrice, highestPrice, lowestPrice, averageVolume, totalVolume, percentageChange }
  });
```

### Success Criteria
- ✅ CORS allows requests from frontend origin
- ✅ Data returned in expected JSON format
- ✅ Filtering works correctly
- ✅ Performance acceptable (<500ms for typical queries)

## Journey 3: Yearly Performance Analysis

### Scenario: Analyst Generates Yearly Performance Report

```mermaid
journey
    title Generate Yearly Performance Report
    section Select Analysis
        Choose analysis year: 5: Analyst
        Request yearly analysis: 5: Analyst
        Wait for processing: 3: Analyst
    section Review Results
        View all ticker results: 5: Analyst
        Identify top performers: 5: Analyst
        Identify worst performers: 5: Analyst
        Note highest volume: 5: Analyst
    section Export Data
        Copy JSON response: 4: Analyst
        Import to spreadsheet: 4: Analyst
        Create visualizations: 5: Analyst
```

### Detailed Flow

```mermaid
sequenceDiagram
    actor Analyst
    participant Tool as Analysis Tool<br/>(Postman/Insomnia)
    participant API as StockAnalysis.API
    participant Analysis as AnalysisService
    participant Data as CsvDataService
    
    Note over Analyst,Data: Single Year Analysis
    
    Analyst->>Tool: Create GET request<br/>/api/analysis/yearly/2020
    Tool->>API: GET /api/analysis/yearly/2020
    activate API
    
    API->>Analysis: GetYearlyAnalysisAsync(2020)
    activate Analysis
    
    Analysis->>Data: Load all stocks for 2020
    Data-->>Analysis: All 2020 stock records
    
    Analysis->>Analysis: Extract unique tickers
    
    loop For each ticker (AAPL, MSFT, GOOGL...)
        Analysis->>Data: Load ticker stocks for 2020
        Analysis->>Analysis: Calculate:<br/>- Yearly change<br/>- Percent change<br/>- Total volume
        Analysis->>Analysis: Create YearlyResult
    end
    
    Analysis->>Analysis: Identify:<br/>- Greatest % increase<br/>- Greatest % decrease<br/>- Greatest total volume
    
    Analysis-->>API: YearlyAnalysis object
    deactivate Analysis
    
    API-->>Tool: 200 OK + JSON
    deactivate API
    
    Tool-->>Analyst: Display results
    
    Note over Analyst: Multi-Year Comparison
    
    Analyst->>Tool: Create GET request<br/>/api/analysis/multi-year?startYear=2018&endYear=2020
    Tool->>API: GET /api/analysis/multi-year?startYear=2018&endYear=2020
    activate API
    
    loop For year 2018, 2019, 2020
        API->>Analysis: GetYearlyAnalysisAsync(year)
        Analysis-->>API: YearlyAnalysis
    end
    
    API-->>Tool: 200 OK + Array of YearlyAnalysis
    deactivate API
    
    Tool-->>Analyst: Display 3-year comparison
```

### Response Structure

```json
{
  "year": 2020,
  "results": [
    {
      "ticker": "AAPL",
      "yearlyChange": 45.32,
      "percentChange": 61.23,
      "totalVolume": 34829481600
    },
    {
      "ticker": "TSLA",
      "yearlyChange": 520.15,
      "percentChange": 743.44,
      "totalVolume": 52847392000
    }
  ],
  "greatestPercentIncrease": {
    "ticker": "TSLA",
    "percentChange": 743.44
  },
  "greatestPercentDecrease": {
    "ticker": "XYZ",
    "percentChange": -45.67
  },
  "greatestTotalVolume": {
    "ticker": "TSLA",
    "totalVolume": 52847392000
  }
}
```

### Success Criteria
- ✅ Analysis completes for all tickers
- ✅ Correct identification of top/bottom performers
- ✅ Accurate volume calculations
- ✅ Multi-year comparison available

## Journey 4: Continuous Data Updates

### Scenario: Automated System Adds Daily Stock Data

```mermaid
journey
    title Automated Daily Data Update
    section Scheduled Job
        Trigger at market close: 5: System
        Fetch latest data: 5: System
        Transform to JSON: 5: System
    section API Integration
        POST to import endpoint: 5: System
        Receive confirmation: 5: System
        Log success: 5: System
    section Validation
        Query updated data: 5: System
        Verify record count: 5: System
        Alert on errors: 3: System
```

### Detailed Flow

```mermaid
sequenceDiagram
    participant Scheduler as Cron Job/Scheduler
    participant Script as Python/Node Script
    participant External as External Data Source
    participant API as StockAnalysis.API
    participant Monitor as Monitoring System
    
    Note over Scheduler,Monitor: Daily 4:30 PM ET
    
    Scheduler->>Script: Trigger daily update job
    activate Script
    
    Script->>External: Fetch latest stock data<br/>(Alpha Vantage, Yahoo Finance, etc.)
    External-->>Script: CSV/JSON data
    
    Script->>Script: Transform to StockImportDto format
    Script->>Script: Prepare JSON payload
    
    Script->>API: POST /api/stocks/import<br/>Content-Type: application/json<br/>[{ticker, date, open, high, low, close, volume}]
    activate API
    
    API->>API: Validate payload
    API->>API: Transform & save stocks
    API-->>Script: 200 OK<br/>{"message": "Successfully imported 500 records"}
    deactivate API
    
    Script->>Script: Log success
    Script->>Monitor: Send success metric
    
    Note over Script: Verification step
    
    Script->>API: GET /api/stocks?ticker=AAPL&startDate=today
    API-->>Script: Today's AAPL data
    
    Script->>Script: Verify record exists
    
    alt Verification successful
        Script->>Monitor: Send health check: OK
    else Verification failed
        Script->>Monitor: Send alert: Data missing
    end
    
    deactivate Script
```

### Automation Script Example

```python
import requests
import schedule
import time
from datetime import datetime

API_BASE = "http://localhost:5001/api"

def daily_stock_update():
    # Fetch data from external source
    stocks_data = fetch_from_external_source()
    
    # Transform to API format
    payload = [
        {
            "ticker": stock["symbol"],
            "date": stock["date"],
            "open": stock["open"],
            "high": stock["high"],
            "low": stock["low"],
            "close": stock["close"],
            "volume": stock["volume"]
        }
        for stock in stocks_data
    ]
    
    # Import via API
    response = requests.post(
        f"{API_BASE}/stocks/import",
        json=payload,
        headers={"Content-Type": "application/json"}
    )
    
    if response.status_code == 200:
        print(f"Successfully imported {len(payload)} records")
        verify_import()
    else:
        print(f"Import failed: {response.text}")
        send_alert()

def verify_import():
    today = datetime.now().strftime("%Y-%m-%d")
    response = requests.get(
        f"{API_BASE}/stocks",
        params={"startDate": today}
    )
    
    if response.status_code == 200:
        count = len(response.json())
        print(f"Verified: {count} records for {today}")

# Schedule daily at 4:30 PM ET
schedule.every().day.at("16:30").do(daily_stock_update)

while True:
    schedule.run_pending()
    time.sleep(60)
```

### Success Criteria
- ✅ Automated job runs on schedule
- ✅ Data successfully imported
- ✅ Verification confirms data availability
- ✅ Monitoring system notified

## Journey 5: Troubleshooting Data Issues

### Scenario: Developer Investigates Missing Data

```mermaid
journey
    title Troubleshoot Missing Stock Data
    section Identify Issue
        User reports missing data: 2: Developer
        Check API logs: 3: Developer
        Query specific ticker: 3: Developer
    section Diagnose Problem
        Check date range: 4: Developer
        Verify ticker symbol: 4: Developer
        Test with Swagger: 5: Developer
    section Resolve
        Identify incorrect filter: 5: Developer
        Correct query parameters: 5: Developer
        Verify data returned: 5: Developer
```

### Detailed Flow

```mermaid
sequenceDiagram
    actor Developer
    participant Logs as Application Logs
    participant Swagger as Swagger UI
    participant API as StockAnalysis.API
    
    Note over Developer: Issue: Frontend shows no data for AAPL in 2020
    
    Developer->>Logs: Check API logs
    Logs-->>Developer: No errors, requests returning empty arrays
    
    Developer->>Swagger: Navigate to /api/stocks
    Developer->>Swagger: Test query:<br/>ticker=AAPL&startDate=2020-01-01&endDate=2020-12-31
    
    Swagger->>API: GET request with parameters
    API-->>Swagger: 200 OK + empty array []
    
    Note over Developer: Data should exist, investigate further
    
    Developer->>Swagger: Test without filters: GET /api/stocks
    Swagger->>API: GET /api/stocks
    API-->>Swagger: 200 OK + [many records]
    
    Developer->>Developer: Inspect returned records
    
    Note over Developer: Discovery: AAPL ticker stored as "aapl" (lowercase)
    
    Developer->>Swagger: Test query: ticker=aapl&startDate=2020-01-01
    Swagger->>API: GET /api/stocks?ticker=aapl
    API-->>Swagger: 200 OK + [252 AAPL records]
    
    Note over Developer: Solution: Case-insensitive comparison working,<br/>but data was imported with lowercase
    
    Developer->>Developer: Update import script to uppercase ticker
    Developer->>Developer: Or update frontend to normalize ticker input
```

### Common Issues & Resolutions

| Issue | Diagnosis | Resolution |
|-------|-----------|------------|
| No data returned | Wrong date format | Use ISO format: YYYY-MM-DD |
| Empty results | Ticker case mismatch | API handles case-insensitive, but ensure consistency |
| 404 errors | Invalid stock ID | Verify ID exists before querying |
| 400 Bad Request | Invalid year parameter | Check year range (1900-current) |
| 500 Server Error | File corruption | Check API logs, verify CSV file integrity |
| Slow queries | Large dataset | Consider adding date range filters |

## Journey 6: API Integration Testing

### Scenario: QA Engineer Tests API Endpoints

```mermaid
journey
    title API Integration Testing
    section Setup
        Start API locally: 5: QA Engineer
        Open Swagger UI: 5: QA Engineer
        Prepare test data: 4: QA Engineer
    section Execute Tests
        Test GET endpoints: 5: QA Engineer
        Test POST endpoints: 5: QA Engineer
        Test error scenarios: 5: QA Engineer
        Verify responses: 4: QA Engineer
    section Report
        Document results: 5: QA Engineer
        Log defects: 3: QA Engineer
        Update test suite: 5: QA Engineer
```

### Test Scenarios

```mermaid
graph TB
    Start[Start Testing] --> Import[Import Test Data]
    
    Import --> Query1[Test: GET /api/stocks]
    Query1 --> Query2[Test: GET /api/stocks with filters]
    Query2 --> Query3[Test: GET /api/stocks/tickers]
    Query3 --> Query4[Test: GET /api/stocks/{id}]
    
    Query4 --> Analysis1[Test: GET /api/analysis/yearly/{year}]
    Analysis1 --> Analysis2[Test: GET /api/analysis/multi-year]
    
    Analysis2 --> Error1[Test: Invalid year → 400]
    Error1 --> Error2[Test: Invalid ID → 404]
    Error2 --> Error3[Test: Empty file → 400]
    
    Error3 --> Report[Generate Test Report]
    
    style Import fill:#4caf50
    style Report fill:#2196f3
```

### Success Criteria Summary

| Journey | Key Metrics | Success Rate |
|---------|-------------|--------------|
| **Data Import** | Import speed, accuracy | 99%+ records imported |
| **Query Data** | Response time, correctness | <500ms, 100% accurate |
| **Yearly Analysis** | Calculation accuracy | 100% correct aggregations |
| **Automated Updates** | Reliability, uptime | 99.9%+ success rate |
| **Troubleshooting** | Resolution time | <30 min average |
| **Integration Testing** | Test coverage | 90%+ pass rate |

## User Experience Considerations

### API Response Times

```mermaid
graph LR
    subgraph "Expected Performance"
        Q1[Simple Query<br/>Single ticker] -->|< 100ms| R1[Fast]
        Q2[Filtered Query<br/>Date range] -->|< 300ms| R2[Acceptable]
        Q3[Yearly Analysis<br/>All tickers] -->|< 2s| R3[Tolerable]
        Q4[Multi-year Analysis<br/>3+ years] -->|< 5s| R4[Acceptable]
    end
    
    style R1 fill:#4caf50
    style R2 fill:#8bc34a
    style R3 fill:#ff9800
    style R4 fill:#ff9800
```

### Error Messaging Quality

- ✅ **Clear Error Messages**: "Invalid year" vs "Bad Request"
- ✅ **Structured Responses**: Consistent JSON format
- ✅ **HTTP Status Codes**: Proper use of 200, 400, 404, 500
- ✅ **Logging**: Detailed server-side logs for debugging

### CORS & Frontend Integration

- ✅ Configured for localhost:3000
- ✅ Preflight requests handled
- ✅ Credentials not required (public API)
- ⚠️ Production: Update CORS for production domains
