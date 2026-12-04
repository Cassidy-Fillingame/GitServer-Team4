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
* PostgresSQL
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
   git clone <https://github.com/Cassidy-Fillingame/GitServer-Team4.git>
   cd GitServer-Team4
