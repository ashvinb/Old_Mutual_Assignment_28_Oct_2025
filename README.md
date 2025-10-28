# Country Explorer Application

A full-stack application built with .NET 8, ASP.NET Core Web API, Blazor Server, and SQL Server LocalDB. This application retrieves and displays country information including flags, population, and capital cities.

## 🏗️ Architecture

The solution follows **Clean Architecture** with clear separation of concerns:

```
CountryExplorer/
├── Domain Layer          # Entities, Interfaces (no dependencies)
├── Application Layer     # Business Logic, DTOs, Services
├── Infrastructure Layer  # Data Access, External APIs, Repositories
├── API Layer            # REST API Controllers, Middleware
└── Presentation Layer   # Blazor Server UI
```

## ✅ Prerequisites

Before running this application, ensure you have:

- **.NET 8 SDK** - [Download Here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server LocalDB** - Included with Visual Studio or [Download Here](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- **Visual Studio 2022** (Optional) or **VS Code** with C# extension
- **Git** for version control

## 🚀 Setup Instructions

### 1. Clone the Repository

```bash
git clone <repository-url>
cd Old_Mutual_Assignment
```

### 2. Restore NuGet Packages

```bash
dotnet restore CountryExplorer.sln
```

### 3. Update Database

The application will automatically apply migrations and seed data on first run. To manually update:

```bash
cd src/CountryExplorer.API
dotnet ef database update --project ../CountryExplorer.Infrastructure
```

### 4. Build the Solution

```bash
dotnet build CountryExplorer.sln --configuration Release
```

### 5. Run the Application

#### Option 1: Using .NET CLI

**Terminal 1 - Run API (default: https://localhost:7000)**
```bash
cd src/CountryExplorer.API
dotnet run
```

**Terminal 2 - Run Blazor App (default: https://localhost:7001)**
```bash
cd src/CountryExplorer.BlazorApp
dotnet run
```

#### Option 2: Using Docker (Recommended)

**Prerequisites:**
- Docker Desktop installed and running
- Docker Compose (included with Docker Desktop)

**Run all services with Docker Compose:**

```bash
cd docker
docker-compose up -d
```

This will start:
- **SQL Server 2022** container on port `1433`
- **Country Explorer API** on port `5000`
- **Blazor App** on port `7134`

**Access the application:**
- **API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **Blazor App**: http://localhost:7134

**Stop all services:**
```bash
docker-compose down
```

**View logs:**
```bash
docker logs countryexplorer-api
docker logs countryexplorer-blazor
docker logs countryexplorer-db
```

## 🔧 Configuration

### API Configuration (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CountryExplorerDb;..."
  }
}
```

### Blazor Configuration (appsettings.json)
```json
{
  "ApiBaseUrl": "https://localhost:7000/"
}
```

