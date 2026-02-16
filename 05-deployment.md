# Deployment Architecture

# Deployment Architecture

## Deployment Overview

StockAnalysis.API is a .NET 7.0 web application designed for flexible deployment across multiple environments, from local development to production servers.

```mermaid
graph TB
    subgraph "Development Environment"
        DevMachine[Developer Machine]
        VSCode[VS Code / Visual Studio]
        Kestrel[Kestrel Server<br/>Port 5001/7001]
        LocalCSV[Local CSV File<br/>Data/stocks.csv]
    end
    
    subgraph "Staging Environment"
        StagingServer[Staging Server]
        IIS[IIS / Kestrel]
        StagingCSV[Staging CSV<br/>or SQL Server]
    end
    
    subgraph "Production Environment"
        ProdServer[Production Server]
        LoadBalancer[Load Balancer<br/>Optional]
        ProdKestrel[Kestrel/IIS]
        ProdDB[SQL Server<br/>or CSV Storage]
    end
    
    DevMachine --> VSCode
    VSCode --> Kestrel
    Kestrel --> LocalCSV
    
    StagingServer --> IIS
    IIS --> StagingCSV
    
    LoadBalancer --> ProdKestrel
    ProdKestrel --> ProdDB
    
    style Kestrel fill:#4caf50
    style IIS fill:#2196f3
    style ProdKestrel fill:#ff9800
```

## Local Development Setup

### Prerequisites

```mermaid
graph LR
    subgraph "Required Software"
        NET[.NET 7.0 SDK]
        IDE[VS Code or<br/>Visual Studio 2022]
        Git[Git]
    end
    
    subgraph "Optional Tools"
        Postman[Postman/Insomnia<br/>API Testing]
        Docker[Docker Desktop<br/>Containerization]
    end
    
    NET --> IDE
    IDE --> Git
    Git -.-> Postman
    Postman -.-> Docker
    
    style NET fill:#512bd4,color:#fff
    style IDE fill:#007acc,color:#fff
```

### Installation Steps

```bash
# 1. Clone repository
git clone <repository-url>
cd StockAnalysis.API

# 2. Restore NuGet packages
dotnet restore

# 3. Build project
dotnet build

# 4. Run application
dotnet run

# 5. Access Swagger UI
# Navigate to: http://localhost:5001/swagger
```

### Development Environment Configuration

```mermaid
graph TB
    subgraph "Configuration Files"
        AppSettings[appsettings.json<br/>Base configuration]
        DevSettings[appsettings.Development.json<br/>Dev overrides]
        LaunchSettings[launchSettings.json<br/>Debug profiles]
    end
    
    subgraph "Environment Variables"
        AspNetEnv[ASPNETCORE_ENVIRONMENT<br/>= Development]
    end
    
    subgraph "Runtime Settings"
        Ports[HTTP: 5001<br/>HTTPS: 7001]
        CORS[CORS: localhost:3000]
        Logging[LogLevel: Information]
        Storage[CSV: Data/stocks.csv]
    end
    
    AppSettings --> Runtime[Runtime Configuration]
    DevSettings --> Runtime
    LaunchSettings --> Runtime
    AspNetEnv --> Runtime
    
    Runtime --> Ports
    Runtime --> CORS
    Runtime --> Logging
    Runtime --> Storage
```

### Development Launch Profiles

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "https://localhost:7001;http://localhost:5001",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## Production Deployment Architecture

### Deployment Options

```mermaid
graph TB
    subgraph "Deployment Strategies"
        Strategy1[Windows Server<br/>+ IIS]
        Strategy2[Linux Server<br/>+ Systemd]
        Strategy3[Docker Container<br/>+ Container Orchestration]
        Strategy4[Azure App Service]
        Strategy5[AWS EC2/ECS]
    end
    
    Strategy1 -->|Traditional| Windows[Windows Infrastructure]
    Strategy2 -->|Modern| Linux[Linux Infrastructure]
    Strategy3 -->|Containerized| Cloud[Cloud-Native]
    Strategy4 -->|PaaS| Azure[Azure Cloud]
    Strategy5 -->|PaaS/IaaS| AWS[AWS Cloud]
    
    style Strategy1 fill:#0078d4
    style Strategy2 fill:#77b300
    style Strategy3 fill:#0db7ed
    style Strategy4 fill:#0089d6
    style Strategy5 fill:#ff9900
```

### Option 1: Windows Server + IIS Deployment

```mermaid
sequenceDiagram
    participant Dev as Developer
    participant Build as Build Server
    participant IIS as IIS Server
    participant AppPool as Application Pool
    participant Kestrel as Kestrel (in-process)
    
    Dev->>Build: Push code to repository
    Build->>Build: dotnet publish -c Release
    Build->>Build: Create deployment package
    
    Build->>IIS: Copy files to wwwroot
    IIS->>IIS: Configure web.config
    IIS->>AppPool: Create/Update App Pool
    
    AppPool->>Kestrel: Start ASP.NET Core Module
    Kestrel->>Kestrel: Initialize application
    Kestrel-->>IIS: Application ready
    
    IIS-->>Dev: Deployment complete
```

#### IIS Configuration (web.config)

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*" 
             modules="AspNetCoreModuleV2" 
             resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet" 
                  arguments=".\StockAnalysis.API.dll" 
                  stdoutLogEnabled="true" 
                  stdoutLogFile=".\logs\stdout" 
                  hostingModel="inprocess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

### Option 2: Linux Server + Systemd

```mermaid
graph TB
    subgraph "Linux Deployment Stack"
        Nginx[Nginx<br/>Reverse Proxy<br/>Port 80/443]
        Systemd[Systemd Service<br/>stockanalysis.service]
        Kestrel[Kestrel Server<br/>Port 5001]
        CSV[CSV File Storage<br/>/var/stockanalysis/data]
    end
    
    Internet[Internet] --> Nginx
    Nginx -->|Proxy| Kestrel
    Systemd -->|Manages| Kestrel
    Kestrel --> CSV
    
    style Nginx fill:#009639,color:#fff
    style Systemd fill:#333,color:#fff
```

#### Systemd Service Configuration

```ini
[Unit]
Description=Stock Analysis API
After=network.target

[Service]
Type=notify
User=www-data
WorkingDirectory=/var/www/stockanalysis
ExecStart=/usr/bin/dotnet /var/www/stockanalysis/StockAnalysis.API.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=stockanalysis-api
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

#### Nginx Reverse Proxy Configuration

```nginx
server {
    listen 80;
    server_name api.stockanalysis.com;
    
    location / {
        proxy_pass http://localhost:5001;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### Option 3: Docker Containerization

```mermaid
graph TB
    subgraph "Docker Build Process"
        Dockerfile[Dockerfile]
        Build[docker build]
        Image[Docker Image<br/>stockanalysis-api:latest]
    end
    
    subgraph "Docker Runtime"
        Container[Docker Container]
        Volume[Volume Mount<br/>/data → /app/Data]
        Network[Bridge Network<br/>Port 5001:5001]
    end
    
    Dockerfile --> Build
    Build --> Image
    Image --> Container
    Container --> Volume
    Container --> Network
    
    style Image fill:#0db7ed,color:#fff
    style Container fill:#0db7ed,color:#fff
```

#### Dockerfile

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

COPY ["StockAnalysis.API.csproj", "./"]
RUN dotnet restore "StockAnalysis.API.csproj"

COPY . .
RUN dotnet build "StockAnalysis.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "StockAnalysis.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final
WORKDIR /app

# Create data directory
RUN mkdir -p /app/Data

EXPOSE 5001

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StockAnalysis.API.dll"]
```

#### Docker Compose Configuration

```yaml
version: '3.8'

services:
  stockanalysis-api:
    build:
      context: .
      dockerfile: Dockerfile
    ports:
      - "5001:5001"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:5001
    volumes:
      - ./data:/app/Data
      - ./logs:/app/logs
    restart: unless-stopped
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:5001/api/stocks/tickers"]
      interval: 30s
      timeout: 10s
      retries: 3
      start_period: 40s
```

### Option 4: Azure App Service Deployment

```mermaid
sequenceDiagram
    participant Dev as Developer
    participant Git as Git Repository
    participant Azure as Azure DevOps
    participant AppService as Azure App Service
    participant Storage as Azure Storage<br/>(CSV files)
    
    Dev->>Git: Push code
    Git->>Azure: Trigger CI/CD pipeline
    
    Azure->>Azure: Build .NET application
    Azure->>Azure: Run tests
    Azure->>Azure: Create deployment package
    
    Azure->>AppService: Deploy to App Service
    AppService->>AppService: Configure environment
    AppService->>Storage: Mount storage for CSV
    
    AppService-->>Azure: Deployment successful
    Azure-->>Dev: Notification
```

#### Azure App Service Configuration

```json
{
  "name": "stockanalysis-api",
  "location": "East US",
  "sku": {
    "name": "B1",
    "tier": "Basic"
  },
  "properties": {
    "serverFarmId": "/subscriptions/{sub-id}/resourceGroups/{rg}/providers/Microsoft.Web/serverfarms/stockanalysis-plan",
    "siteConfig": {
      "netFrameworkVersion": "v7.0",
      "appSettings": [
        {
          "name": "ASPNETCORE_ENVIRONMENT",
          "value": "Production"
        },
        {
          "name": "WEBSITE_RUN_FROM_PACKAGE",
          "value": "1"
        }
      ],
      "cors": {
        "allowedOrigins": ["https://stockanalysis-frontend.azurewebsites.net"]
      }
    }
  }
}
```

## CI/CD Pipeline

### GitHub Actions Workflow

```yaml
name: Build and Deploy

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 7.0.x
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Test
      run: dotnet test --no-build --verbosity normal
    
    - name: Publish
      run: dotnet publish -c Release -o ./publish
    
    - name: Upload artifact
      uses: actions/upload-artifact@v3
      with:
        name: stockanalysis-api
        path: ./publish

  deploy:
    needs: build
    runs-on: ubuntu-latest
    if: github.ref == 'refs/heads/main'
    
    steps:
    - name: Download artifact
      uses: actions/download-artifact@v3
      with:
        name: stockanalysis-api
    
    - name: Deploy to Azure App Service
      uses: azure/webapps-deploy@v2
      with:
        app-name: stockanalysis-api
        publish-profile: ${{ secrets.AZURE_WEBAPP_PUBLISH_PROFILE }}
```

### Deployment Pipeline Flow

```mermaid
graph LR
    subgraph "Source Control"
        Git[Git Push]
    end
    
    subgraph "CI Pipeline"
        Restore[Restore Packages]
        Build[Build]
        Test[Run Tests]
        Publish[Publish Artifacts]
    end
    
    subgraph "CD Pipeline"
        Deploy[Deploy to Environment]
        Smoke[Smoke Tests]
        Monitor[Health Check]
    end
    
    Git --> Restore
    Restore --> Build
    Build --> Test
    Test --> Publish
    Publish --> Deploy
    Deploy --> Smoke
    Smoke --> Monitor
    
    style Test fill:#4caf50
    style Deploy fill:#ff9800
    style Monitor fill:#2196f3
```

## Environment Configuration

### Configuration by Environment

```mermaid
graph TB
    subgraph "Development"
        DevConfig[appsettings.Development.json]
        DevFeatures[- Swagger enabled<br/>- Detailed logging<br/>- CORS: localhost:3000<br/>- CSV: local file]
    end
    
    subgraph "Staging"
        StagingConfig[appsettings.Staging.json]
        StagingFeatures[- Swagger enabled<br/>- Info logging<br/>- CORS: staging domain<br/>- CSV or Test DB]
    end
    
    subgraph "Production"
        ProdConfig[appsettings.Production.json]
        ProdFeatures[- Swagger disabled<br/>- Warning logging<br/>- CORS: production domain<br/>- SQL Server recommended]
    end
    
    DevConfig --> DevFeatures
    StagingConfig --> StagingFeatures
    ProdConfig --> ProdFeatures
    
    style DevConfig fill:#4caf50
    style StagingConfig fill:#ff9800
    style ProdConfig fill:#f44336,color:#fff
```

### Production Configuration Example

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "StockAnalysis.API": "Information"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-sql-server.database.windows.net;Database=StockAnalysisDB;User Id=apiuser;Password=${SQL_PASSWORD};"
  },
  "Cors": {
    "AllowedOrigins": ["https://stockanalysis.com", "https://www.stockanalysis.com"]
  },
  "DataStorage": {
    "Type": "SqlServer",
    "CsvPath": "/data/stocks.csv"
  }
}
```

## Monitoring & Health Checks

### Health Check Endpoint Implementation

```csharp
// Program.cs
builder.Services.AddHealthChecks()
    .AddCheck("CSV_Storage", () => 
    {
        var csvPath = builder.Configuration["DataStorage:CsvPath"];
        return File.Exists(csvPath) 
            ? HealthCheckResult.Healthy("CSV file accessible")
            : HealthCheckResult.Unhealthy("CSV file not found");
    });

app.MapHealthChecks("/health");
```

### Monitoring Architecture

```mermaid
graph TB
    subgraph "Application"
        API[StockAnalysis.API]
        HealthCheck[/health endpoint]
        Logs[Application Logs]
    end
    
    subgraph "Monitoring Tools"
        AppInsights[Azure Application Insights]
        Prometheus[Prometheus]
        Grafana[Grafana Dashboard]
    end
    
    subgraph "Alerting"
        Alerts[Alert Manager]
        Email[Email Notifications]
        Slack[Slack Integration]
    end
    
    API --> HealthCheck
    API --> Logs
    
    HealthCheck --> Prometheus
    Logs --> AppInsights
    
    Prometheus --> Grafana
    AppInsights --> Grafana
    
    Grafana --> Alerts
    Alerts --> Email
    Alerts --> Slack
    
    style HealthCheck fill:#4caf50
    style Alerts fill:#f44336,color:#fff
```

## Scaling Considerations

### Horizontal Scaling Architecture

```mermaid
graph TB
    subgraph "Load Balancer"
        LB[Load Balancer<br/>Azure Load Balancer or Nginx]
    end
    
    subgraph "API Instances"
        API1[API Instance 1<br/>Pod/Container]
        API2[API Instance 2<br/>Pod/Container]
        API3[API Instance 3<br/>Pod/Container]
    end
    
    subgraph "Shared Storage"
        DB[(SQL Server Database<br/>Recommended for scale)]
        Cache[Redis Cache<br/>Optional]
    end
    
    Internet[Internet Traffic] --> LB
    LB --> API1
    LB --> API2
    LB --> API3
    
    API1 --> DB
    API2 --> DB
    API3 --> DB
    
    API1 -.-> Cache
    API2 -.-> Cache
    API3 -.-> Cache
    
    style LB fill:#ff9800
    style DB fill:#2196f3
    style Cache fill:#9c27b0,color:#fff
```

### Scaling Recommendations

| Current State | Recommendation | Reason |
|---------------|----------------|--------|
| **CSV Storage** | Migrate to SQL Server | File locking limits concurrency |
| **Single Instance** | Add load balancer + 2+ instances | High availability |
| **No Caching** | Add Redis for frequently queried data | Reduce database load |
| **Synchronous Operations** | Already async/await | ✅ Ready for scale |

## Security Considerations

### Production Security Checklist

```mermaid
graph TB
    subgraph "Security Layers"
        SSL[SSL/TLS<br/>HTTPS Only]
        Auth[Authentication<br/>API Keys/JWT]
        RateLimit[Rate Limiting<br/>Throttling]
        Validation[Input Validation<br/>SQL Injection Prevention]
    end
    
    subgraph "Infrastructure Security"
        Firewall[Firewall Rules]
        Secrets[Secret Management<br/>Azure Key Vault]
        Network[Network Isolation<br/>VNet/Security Groups]
    end
    
    SSL --> Auth
    Auth --> RateLimit
    RateLimit --> Validation
    
    Firewall --> Network
    Secrets --> Network
    
    style SSL fill:#4caf50
    style Auth fill:#ff9800
    style Secrets fill:#f44336,color:#fff
```

### Security Hardening Steps

1. ✅ **HTTPS Only**: Force HTTPS redirection
2. ⚠️ **Authentication**: Currently none - add API keys or OAuth
3. ⚠️ **Rate Limiting**: Not implemented - add throttling
4. ✅ **Input Validation**: Data annotations in place
5. ⚠️ **CORS**: Configured but allows localhost - update for production
6. ⚠️ **Secrets**: Hardcoded in appsettings - use environment variables or Key Vault

## Backup & Recovery

### Backup Strategy

```mermaid
graph LR
    subgraph "Data Sources"
        CSV[CSV File<br/>Data/stocks.csv]
        Config[Configuration Files]
        Logs[Application Logs]
    end
    
    subgraph "Backup Process"
        Schedule[Scheduled Backup<br/>Daily 2 AM]
        Compress[Compress & Archive]
        Upload[Upload to Storage]
    end
    
    subgraph "Storage Locations"
        Local[Local Backup<br/>/backups]
        Cloud[Cloud Storage<br/>Azure Blob/S3]
        Archive[Archive Storage<br/>Glacier/Cool Tier]
    end
    
    CSV --> Schedule
    Config --> Schedule
    Logs --> Schedule
    
    Schedule --> Compress
    Compress --> Upload
    
    Upload --> Local
    Upload --> Cloud
    Cloud -->|30+ days| Archive
    
    style Schedule fill:#ff9800
    style Cloud fill:#2196f3
```

### Recovery Procedures

```mermaid
sequenceDiagram
    participant Admin
    participant Backup as Backup Storage
    participant Server as Production Server
    participant API as API Application
    
    Note over Admin: Data loss detected
    
    Admin->>Backup: Identify latest valid backup
    Backup-->>Admin: backup_2024-01-15.zip
    
    Admin->>Server: Stop API service
    Server->>API: Graceful shutdown
    
    Admin->>Backup: Download backup file
    Backup-->>Admin: Transfer backup
    
    Admin->>Server: Extract backup to Data folder
    Admin->>Server: Verify file integrity
    
    Admin->>Server: Start API service
    Server->>API: Initialize with restored data
    
    Admin->>API: Health check
    API-->>Admin: 200 OK - Service healthy
    
    Admin->>Admin: Verify data via API
```

## Deployment Checklist

### Pre-Deployment

- [ ] Run all unit tests
- [ ] Update version number
- [ ] Review configuration for target environment
- [ ] Update CORS allowed origins
- [ ] Verify database connection string
- [ ] Check storage paths
- [ ] Review log levels

### Deployment

- [ ] Create backup of current version
- [ ] Deploy application files
- [ ] Update configuration files
- [ ] Restart application service
- [ ] Verify application starts successfully
- [ ] Check health endpoint

### Post-Deployment

- [ ] Verify API endpoints respond
- [ ] Test data import functionality
- [ ] Run smoke tests
- [ ] Monitor logs for errors
- [ ] Verify CORS working
- [ ] Check performance metrics
- [ ] Update documentation

## Summary

| Deployment Target | Complexity | Best For | Estimated Setup Time |
|------------------|------------|----------|---------------------|
| **Local Development** | Low | Development, testing | 15 minutes |
| **Windows + IIS** | Medium | Traditional enterprise | 2-4 hours |
| **Linux + Systemd** | Medium | Modern servers | 2-3 hours |
| **Docker** | Medium | Containerized deployments | 1-2 hours |
| **Azure App Service** | Low | Cloud PaaS | 1 hour |
| **Kubernetes** | High | Large-scale orchestration | 8+ hours |

**Recommended Production Stack:**
- **Small Scale**: Azure App Service + Azure SQL Database
- **Medium Scale**: Docker + Load Balancer + SQL Server
- **Large Scale**: Kubernetes + SQL Server + Redis Cache
