# MrpLayeredServer

MrpLayeredServer is a C#/.NET 8 server application created for a retake exam. It demonstrates a layered architecture for a media-rating and user-management system, with separate projects for API presentation, business logic, data access, shared models, and tests.

The server provides HTTP endpoints for account registration and login, user logout and profiles, media entries, and media ratings. PostgreSQL is used as the database, and Docker Compose provides a local database container.

## Features

- User registration and login
- Authentication token generation
- User logout and session validation
- User profile management
- Media entry creation and retrieval
- Media searching and filtering
- Media ratings
- Average rating calculation
- Repository and service interfaces for separation of concerns
- NUnit unit tests for the business logic layer

## Technology Stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Framework | .NET 8 |
| HTTP server | Custom `HttpListener`-based server |
| Database | PostgreSQL 16 |
| Database container | Docker Compose |
| Testing | NUnit, NUnit3TestAdapter |
| Test mocking | NSubstitute |
| API testing collection | Bruno |

## Architecture

The application follows a layered design:

```text
HTTP Requests
      ↓
ApiPresentationLayer
      ↓
BusinessLogicLayer
      ↓
DataAccessLayer
      ↓
PostgreSQL
```

- **API Presentation Layer**: Defines HTTP endpoints and starts the server.
- **Business Logic Layer**: Contains validation, services, state management, exceptions, and interfaces.
- **Data Access Layer**: Handles database connections and repository operations.
- **Models**: Contains shared domain types such as credentials, media, ratings, profiles, and sessions.
- **Tests**: Uses NUnit and NSubstitute to test business logic components.

## File System Overview

```text
MrpLayeredServer/
├── ApiPresentationLayer/
│   ├── Endpoints/                 # HTTP endpoint implementations
│   ├── Http/                      # HTTP server infrastructure
│   ├── Program.cs                 # Application composition and entry point
│   └── ApiPresentationLayer.csproj
├── BusinessLogicLayer/
│   ├── Exceptions/                # Application-specific exceptions
│   ├── Interfaces/                # Business-layer contracts
│   ├── Services/                  # Login, logout, media, profile, rating, and registration services
│   ├── UserStatementManagement/   # User authentication and state management
│   └── BusinessLogicLayer.csproj
├── BusinessLogicLayer.Test/
│   ├── TestLoginService.cs
│   ├── TestMediaService.cs
│   ├── TestProfileService.cs
│   ├── TestRatingService.cs
│   ├── TestRegistrationService.cs
│   ├── TestValidation.cs
│   └── BusinessLogicLayer.Test.csproj
├── DataAccessLayer/
│   ├── DBConnect.cs               # PostgreSQL connection implementation
│   ├── UserRepository.cs          # User persistence operations
│   ├── MediaRepository.cs         # Media persistence operations
│   ├── ProfileRepository.cs       # Profile persistence operations
│   ├── RatingRepository.cs        # Rating persistence operations
│   └── * interfaces and project file
├── Models/
│   ├── Credentials.cs
│   ├── Media.cs
│   ├── Rating.cs
│   ├── UserProfile.cs
│   ├── UserSession.cs
│   └── Models.csproj
├── Bruno_Postmann/                # HTTP API request collection
├── .gitignore
├── docker-compose.yaml            # Local PostgreSQL container configuration
├── global.json                    # Required .NET SDK configuration
└── MrpLayeredServer.sln            # Visual Studio solution file
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) or Docker Engine
- Docker Compose
- Optional: an IDE such as Visual Studio or JetBrains Rider

## Getting Started

### 1. Start PostgreSQL

From the repository root, run:

```bash
docker compose up -d
```

The Compose configuration creates a PostgreSQL 16 database named `mydatabase` with:

- Host: `localhost`
- Port: `5432`
- Username: `myuser`
- Password: `mypassword`

### 2. Restore and build

```bash
dotnet restore MrpLayeredServer.sln
dotnet build MrpLayeredServer.sln
```

### 3. Run the server

```bash
dotnet run --project ApiPresentationLayer
```

The server listens on:

```text
http://localhost:8080/
```

Stop the database container when it is no longer needed:

```bash
docker compose down
```

To remove the PostgreSQL volume and all database data:

```bash
docker compose down -v
```

## Running Tests

Run all tests from the repository root:

```bash
dotnet test MrpLayeredServer.sln
```

The test project contains NUnit tests covering:

- Login and registration
- Media operations
- Profile operations
- Rating operations
- Input validation

## Development Notes

- The database credentials in `Program.cs` and `docker-compose.yaml` must match.
- PostgreSQL must be running before the API process starts.
- The API and database use fixed local development settings, so this repository is currently oriented toward local or exam use.
- Keep database credentials and other environment-specific settings outside source control before deploying to a shared or production environment.

## Solution Projects

- `ApiPresentationLayer`: executable HTTP API project
- `BusinessLogicLayer`: application rules and service implementations
- `DataAccessLayer`: database connection and repositories
- `Models`: shared C# domain models
- `BusinessLogicLayer.Test`: NUnit test project
