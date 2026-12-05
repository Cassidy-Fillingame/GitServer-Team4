# GitServer Team 4

A custom Git server and web interface built with .NET 11 using a 5-layer architecture.

## Contributors
* Deanah McDaniel
* Cassidy Fillingame
* Ashley Gomez
* Sophia Jimenez
## Prerequisites

* [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (`11.0.100` or later)

## Tools Used
* PostgreSQL
* ASP.NET Core Web API
* Entity Framework Core
* BackgroundService
* Blazor

## Project Architecture

This solution is organized into five distinct layers to separate concerns:

* **`GitServerDomain`**: Core business models, entities, and rules (zero external dependencies).
* **`GitServerApplication`**: Use cases, business logic workflows, interfaces, and service contracts.
* **`GitServerInfrastructure`**: Database context configurations, file/repository storage, and external integrations.
* **`GitServerApi`**: Backend REST API exposing endpoints to clients.
* **`GitServerClient`**: Blazor frontend user interface.

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Cassidy-Fillingame/GitServer-Team4.git
   cd GitServer-Team4
   ```
2. **Configure PostgreSQL.** Set `ConnectionStrings__GitServerDb` to a connection string for your PostgreSQL instance. For local development, set this in your shell or user secrets; do not commit credentials.

   ```bash
   export ConnectionStrings__GitServerDb='Host=localhost;Port=5432;Database=GitServerTeam4;Username=postgres;Password=YourPassword'
   ```

3. **Restore and run the API:**
   ```bash
   dotnet restore GitServerTeam4.slnx
   dotnet run --project GitServerApi
   ```

4. OpenAPI is available at `http://localhost:5199/openapi/v1.json` in Development. See [API.md](API.md) for endpoint details and [Database.md](Database.md) for migrations.

5. **Run tests and enforce the line-coverage target:**
   ```bash
   dotnet test GitServerTeam4.slnx
   ```
   The test project enforces a combined minimum of 80% line coverage. To run the PostgreSQL persistence integration test, set `GITSERVER_POSTGRES_TEST_CONNECTION_STRING` to a dedicated test database connection string as described in [Database.md](Database.md).
