# Flora Guide API 🌿

ASP.NET Core 8.0 Web API for plant identification and information management with Firebase authentication and PostgreSQL database.

## Tech Stack

- **Backend**: ASP.NET Core 8.0
- **Database**: PostgreSQL 17 with Entity Framework Core
- **Authentication**: Firebase Authentication
- **API Documentation**: Swagger/OpenAPI
- **Deployment**: Render (Docker)

## Prerequisites

### macOS

```bash
# Install .NET 8 SDK
brew install --cask dotnet-sdk

# Install PostgreSQL 17
brew install postgresql@17
brew services start postgresql@17

# Verify installations
dotnet --version  # Should show 8.x.x
psql --version    # Should show PostgreSQL 17.x
```

### Windows

1. **Install .NET 8 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Run installer and restart terminal

2. **Install PostgreSQL 17**
   - Download from: https://www.postgresql.org/download/windows/
   - Run installer (remember your superuser password)

3. **Verify installations**
   ```bash
   dotnet --version
   psql --version
   ```

## Local Development Setup

### 1. Clone Repository

```bash
git clone https://github.com/YOUR_USERNAME/flora-guide-backend.git
cd flora-guide-backend/FloraGuide.API
```

### 2. Configure Database

```bash
# Create database
createdb floraguide

# Or using psql
psql postgres
CREATE DATABASE floraguide;
\q
```

### 3. Configure Environment

Create `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=floraguide;Username=YOUR_USERNAME"
  },
  "Firebase": {
    "WebApiKey": "YOUR_FIREBASE_WEB_API_KEY"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

### 4. Install Dependencies & Run Migrations

```bash
dotnet restore
dotnet ef database update
```

### 5. Run the Application

```bash
dotnet run
```

API will be available at:
- Local API: `http://localhost:5171`
- Swagger UI: `http://localhost:5171/swagger`

## Project Structure

```
FloraGuide.API/
├── Controllers/
│   └── AuthController.cs          # Authentication endpoints
├── Services/
│   ├── Interfaces/
│   │   └── IAuthService.cs
│   └── Implementations/
│       └── AuthService.cs         # Firebase authentication logic
├── Repositories/
│   ├── Interfaces/
│   │   └── IUserRepository.cs
│   └── Implementations/
│       └── UserRepository.cs      # Database operations
├── Models/
│   ├── Entities/
│   │   └── User.cs                # User entity
│   └── DTOs/
│       └── AuthDtos.cs            # Request/Response DTOs
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext
├── Migrations/                     # Database migrations
├── Program.cs                      # Application entry point
└── Dockerfile                      # Docker configuration
```

## Architecture

Simple layered architecture following separation of concerns:

**Controller → Service → Repository → Database**

- **Controllers**: Handle HTTP requests/responses
- **Services**: Business logic and Firebase integration
- **Repositories**: Data access layer
- **Models**: Domain entities and DTOs

## Deployment

### Production (Render)

The API is deployed on Render at: `https://flora-guide-backend.onrender.com`

**Environment Variables:**
- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string
- `Firebase__WebApiKey`: Firebase Web API key
- `ASPNETCORE_ENVIRONMENT`: Production

**Note**: Free tier spins down after 15 minutes of inactivity. First request after spin-down may take 30-60 seconds.

### Docker

Build and run locally with Docker:

```bash
docker build -t flora-guide-api .
docker run -p 10000:10000 flora-guide-api
```

## Mobile App

The mobile frontend is built with .NET MAUI and connects to this API.

**API Configuration:**
- Local development: `http://10.0.2.2:5171` (Android Emulator)
- Production: `https://flora-guide-backend.onrender.com`