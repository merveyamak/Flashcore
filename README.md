# Flashcore

Flashcore is an ASP.NET Core MVC application for creating and studying flash cards, with spaced-repetition progress stored per user.

## Requirements

- .NET 10 SDK
- SQL Server LocalDB for local development (or another SQL Server connection string)
- `dotnet-ef` 10.0.16 for applying migrations

## Run locally

If `dotnet ef` is not installed, install the matching tool:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

From the repository root (replace the placeholder with a random value of at least 32 bytes):

```powershell
dotnet user-secrets set "JwtOptions:SecretKey" "replace-with-a-random-secret-at-least-32-bytes-long" --project Flashcore/Flashcore.csproj
dotnet restore Flashcore.slnx
dotnet ef database update --project Flashcore.Data/Flashcore.Data.csproj --startup-project Flashcore/Flashcore.csproj
dotnet run --project Flashcore/Flashcore.csproj
```

Keep the JWT secret in User Secrets for development and in a secret manager/environment variable when deployed. Do not put credentials in `appsettings.json` or commit local settings. The default local connection string targets SQL Server LocalDB and can be overridden with the `ConnectionStrings__DefaultConnection` environment variable.

The MVC study and content-management pages use an HTTP-only authentication cookie issued by `/api/auth/login`. API endpoints continue to accept JWT bearer tokens. Uploaded card images are kept under `Flashcore/wwwroot/uploads/` and are intentionally not versioned; use durable object storage for a deployed environment.

## Build

```powershell
dotnet build Flashcore.slnx --no-restore
```

GitHub Actions runs restore and build on pushes and pull requests.

## Project layout

- `Flashcore`: MVC pages, API controllers, authentication configuration, and static assets.
- `Flashcore.Core`: domain entities, DTOs, repository contracts, and study/token services.
- `Flashcore.Data`: EF Core context, repository implementation, and database migrations.

## Before publishing

A JWT key was previously present in tracked configuration. It has been removed from the current source, but removing it from a file does not erase it from Git history. Rotate that key before publishing or deploying; if the old key was pushed to a public remote, treat it as compromised. Review the repository history and coordinate any history rewrite rather than force-pushing without agreement.
