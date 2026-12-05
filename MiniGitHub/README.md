# Mini GitHub Replacement

Layered ASP.NET Core project (.NET 8, EF Core, SQLite).
Currently implements **USER-01** (two roles: Student, Instructor) and **USER-02** (role set at account creation, immutable).

## Layout
```
src/Domain          Entities and rules (no dependencies)
src/Application     Use cases, repository interfaces (depends on Domain)
src/Infrastructure  EF Core + SQLite (depends on Application, Domain)
src/Api             Presentation: endpoints, validation, DI wiring
tests/Domain.Tests  xUnit tests
docs/adr            Architecture Decision Records
```
Dependencies point inward: Api -> Infrastructure -> Application -> Domain.

## One-time setup
```bash
dotnet new sln -n MiniGitHub
dotnet sln add src/Domain src/Application src/Infrastructure src/Api tests/Domain.Tests
dotnet build
dotnet test
dotnet run --project src/Api
```

## Try it
```bash
curl -X POST http://localhost:5000/users -H "Content-Type: application/json" \
  -d '{"name":"Ada","role":"Instructor"}'
```
(Use the port printed by `dotnet run`.) A bad role returns 400. There is intentionally no endpoint to change a role.
