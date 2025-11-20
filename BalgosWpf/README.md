# BalgosWpf - MVVM CRUD Application

## Setup Instructions

### 1. Create Database Migration
Open Package Manager Console in Visual Studio, set **Default project** to **Framework**, and run:

```powershell
Add-Migration InitialCreate -Context BalgosDbContext
Update-Database -Context BalgosDbContext
```

Or using dotnet CLI from the solution root:

```powershell
dotnet ef migrations add InitialCreate --project Framework --startup-project BalgosWpf --context BalgosDbContext
dotnet ef database update --project Framework --startup-project BalgosWpf --context BalgosDbContext
```

### 2. Connection String Configuration
The connection string is in `appsettings.json`. You can modify it to point to your SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BalgosDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

To get your connection string from Visual Studio:
1. Open **View > SQL Server Object Explorer**
2. Expand your SQL Server instance
3. Right-click on your database > Properties
4. Copy the Connection String
5. Paste it in `appsettings.json`

### 3. Run the Application
Press F5 or click Start in Visual Studio

## Project Structure

```
Solution/
├── Domain/                # Domain Layer (Class Library)
│   ├── Commands/          # Domain command interfaces
│   ├── Models/            # Domain models (DataItem)
│   └── Queries/           # Domain query interfaces
├── Framework/             # Data Access Layer (Class Library)
│   ├── Commands/          # EF Core command implementations
│   ├── DTOs/              # Database DTOs
│   ├── Queries/           # EF Core query implementations
│   ├── BalgosDbContext.cs
│   └── BalgosDbContextFactory.cs
└── BalgosWpf/             # Presentation Layer (WPF App)
    ├── Commands/          # WPF Commands (RelayCommand, AsyncRelayCommand)
    ├── ViewModels/        # MVVM ViewModels
    ├── Views/             # XAML Views
    ├── Stores/            # Application state stores
    ├── HostBuilders/      # Dependency injection extensions
    └── appsettings.json   # Configuration file
```

## Features

- **CRUD Operations**: Create, Read, Update, Delete data items
- **MVVM Pattern**: Clean separation of concerns
- **Entity Framework Core**: Database access with migrations
- **Dependency Injection**: Using Microsoft.Extensions.Hosting
- **SQL Server LocalDB**: Local database for development
- **Editable/Deletable**: Only items displayed in the grid can be edited/deleted

## Usage

1. **Add**: Fill in Name and Description, click "Add"
2. **Update**: Select an item from the grid, modify fields, click "Update"
3. **Delete**: Select an item from the grid, click "Delete"
4. **Refresh**: Click "Refresh" to reload data from database
