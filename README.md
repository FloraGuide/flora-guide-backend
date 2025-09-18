# Flora Guide API 🌿

ASP.NET Core Web API project with PostgreSQL database.

## Prerequisites

### macOS
```bash
# Install .NET 8 SDK
brew install --cask dotnet

# Install PostgreSQL
brew install postgresql@15
brew services start postgresql@15

# Verify installations
dotnet --version  # Should show 8.x.x
psql --version    # Should show PostgreSQL 15.x
```

### Windows
1. **Install .NET 8 SDK**
   - Download from: https://dotnet.microsoft.com/download
   - Run installer and restart terminal

2. **Install PostgreSQL**
   - Download from: https://www.postgresql.org/download/windows/
   - Run installer, remember your superuser password

3. **Verify installations**
   ```cmd
   dotnet --version  # Should show 8.x.x
   psql --version    # Should show PostgreSQL 15.x
   ```

### Development Tools (Optional)
- Visual Studio Code with C# extension
- pgAdmin or DBeaver for database management

## Setup

### 1. Clone and Install
```bash
git clone <repo-url>
cd flora-guide/FloraGuide.API
dotnet restore
```

### 2. Run the Project
```bash
dotnet run
```

Visit: `http://localhost:5171/swagger`

## Project Structure
```
FloraGuide.API/
├── Controllers/
├── Services/
│   ├── Interfaces/
│   └── Implementations/
├── Repositories/
│   ├── Interfaces/
│   └── Implementations/
├── Models/
│   ├── Entities/
│   └── DTOs/
├── Data/
└── Program.cs
```

## Architecture
Simple onion pattern: **Controller → Service → Repository**

## Tech Stack
- ASP.NET Core 8.0
- PostgreSQL + Entity Framework Core
- Swagger for API docs

## Current Status
- ✅ Basic Web API setup
- ✅ Project structure created
- ✅ PostgreSQL packages installed
- ⏳ Database entities and migrations (coming next)