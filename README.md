# Arcanum

A .NET 10 + Aspire 13 playground demonstrating three EF Core patterns with a fantasy-themed domain.

| # | Pattern | Where |
|---|---------|-------|
| 1 | Separate migration service (recommended) | `DataLoader` runs migrations & seeding before `TomeApi` starts |
| 2 | Dashboard interaction — add migration via `IInteractionService` | `data-loader` → **Add Migration** command in Aspire Dashboard |
| 3 | EF Bundle Dockerfile — self-contained migration container | `DataLoader/Dockerfile`, activated via `PublishAsDockerFile()` |

## Projects

- **AppHost** — Aspire orchestration host
- **ServiceDefaults** — Shared Aspire service defaults
- **Core** — Domain entities (`Tome`, `Spell`, `Creature`, `Artifact`, `Lore`), `TomesDbContext`, and EF Core migrations
- **TomeApi** — Minimal API for managing tomes (CRUD)
- **DataLoader** — Hosted worker that applies migrations and seeds data; publishes as an EF Bundle container

## Container Images

Both projects use [Ubuntu Noble Chiseled (distroless)](https://devblogs.microsoft.com/dotnet/dotnet-6-is-now-in-ubuntu-2204/#chiseled-ubuntu-containers) runner images from MCR and a full `sdk:10.0-noble` builder image. Dockerfiles follow a `base` → `builder` → `publisher` → `runner` stage pattern.

| Project | Runner Image |
|---------|-------------|
| `TomeApi` | `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` |
| `DataLoader` (efbundle) | `mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra` |

### Why does DataLoader use the ASP.NET Core runtime image?

The `dotnet ef migrations bundle` command builds a self-contained executable whose runtime requirements are determined by the **full transitive dependency graph of the startup project** — not just the migration logic itself.

`DataLoader` references `ServiceDefaults`, which declares:

```xml
<FrameworkReference Include="Microsoft.AspNetCore.App" />
```

and pulls in `OpenTelemetry.Instrumentation.AspNetCore`, `Microsoft.AspNetCore.Diagnostics.HealthChecks`, and related ASP.NET Core assemblies. Those assemblies are baked into the efbundle and must be resolvable at runtime. Using the base `dotnet/runtime` image would result in `FileNotFoundException` on those assemblies when the bundle starts.

> **Rule of thumb:** the efbundle runner image must match or exceed the runtime requirements of the startup project — if the startup project touches `Microsoft.AspNetCore.App`, you need `dotnet/aspnet`, not `dotnet/runtime`.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for Postgres container)
- [dotnet-ef tool](https://learn.microsoft.com/en-us/ef/core/cli/dotnet) (for adding migrations manually)

```sh
dotnet tool install --global dotnet-ef
```

## Running the App

```sh
dotnet run --project src/AppHost
```

Aspire starts Postgres, runs `DataLoader` (migrations + seed), then starts `TomeApi`. Open the Aspire Dashboard URL printed to the console to see all resources.

## Exercising the API

With the app running, update `@baseUrl` in `arcanum.http` with the `tome-api` endpoint shown in the Aspire Dashboard, then run requests in order:

1. **POST** `/tomes` — create a spellbook, bestiary, and logbook
2. **GET** `/tomes` — list all tomes (copy an `id` for the next steps)
3. **GET** `/tomes/{id}` — fetch a single tome
4. **PUT** `/tomes/{id}` — update the tome
5. **DELETE** `/tomes/{id}` — delete it
6. **GET** `/tomes` — confirm deletion

The OpenAPI spec is available at `/openapi/v1.json`.

## Adding a Migration

### Via Aspire Dashboard (Demo #2)

1. Run the app and open the Aspire Dashboard
2. Find the **data-loader** resource
3. Click the **Add Migration** primary action button
4. Enter a migration name (e.g. `AddSpellDamageProperty`) and confirm
5. The migration files are written to `src/Core/Migrations/`

### Via CLI

```sh
dotnet ef migrations add <MigrationName> \
  --project src/Core \
  --startup-project src/DataLoader \
  --context TomesDbContext
```

For example, to add the `Lore` entity and `TomeType.Lore` enum value that are already defined in `Core`:

```sh
dotnet ef migrations add AddLoreEntity \
  --project src/Core \
  --startup-project src/DataLoader \
  --context TomesDbContext
```

Restart the app — `DataLoader` will apply the new migration automatically on next run.
