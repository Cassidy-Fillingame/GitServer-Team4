# Database

The assignment endpoint uses Entity Framework Core with PostgreSQL through Npgsql. The connection string name is `GitServerDb`; configure it using `ConnectionStrings__GitServerDb` or an equivalent configuration provider. Do not commit credentials.

## Assignment table

The `Assignments` table contains:

| Column | Type | Constraints |
| --- | --- | --- |
| `AssignmentId` | `uuid` | Primary key |
| `Name` | `character varying(200)` | Required |
| `NormalizedName` | `character varying(200)` | Required; trimmed and case-normalized name, unique index |
| `Description` | `character varying(4000)` | Required |
| `DueDate` | `timestamp with time zone` (`timestamptz`) | Required; persisted in UTC |

Assignment names are unique after surrounding whitespace is trimmed and casing is normalized. The original `Name` value is retained; `NormalizedName` is used only for database uniqueness. Applying the uniqueness migration backfills this key for existing rows and creates a unique index. If existing rows collide after normalization, the migration fails without renaming or deleting those rows; resolve the collisions and re-run the migration.

## Migrations

Install the matching EF Core CLI tool if it is not already available:

```bash
dotnet tool install --global dotnet-ef --version 11.0.0
```

With the connection string configured, apply the checked-in migrations:

```bash
dotnet ef database update \
  --project GitServerInfrastructure \
  --startup-project GitServerApi
```

To add a migration after changing the schema:

```bash
dotnet ef migrations add <MigrationName> \
  --project GitServerInfrastructure \
  --startup-project GitServerApi \
  --output-dir Data/Migrations
```

The PostgreSQL repository integration test is opt-in. Point `GITSERVER_POSTGRES_TEST_CONNECTION_STRING` at a dedicated test database; running that test applies migrations and writes a test row before deleting it. Do not point it at a production or shared database.
