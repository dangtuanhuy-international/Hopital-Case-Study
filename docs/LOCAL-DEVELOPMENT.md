# Local Development

## Prerequisites

- PostgreSQL 16 (Docker Compose or local service)
- .NET SDK selected by `global.json` (projects target .NET 8)
- Node.js 20 or later
- Windows 10/11 for the WPF client

Trust HTTPS once: `dotnet dev-certs https --trust`.

## Configure secrets

Committed configuration contains no connection passwords or confidential client secrets. Configure them locally:

```powershell
dotnet user-secrets set "ConnectionStrings:HospitalDatabase" "Host=localhost;Port=5432;Database=hospital_db;Username=hospital;Password=<PASSWORD>" --project src/Hospital.Api
dotnet user-secrets set "Authentication:DevTokenClientSecret" "<LOCAL-DEV-TOKEN-SECRET>" --project src/Hospital.Api

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5433;Database=hospital_identity_db;Username=hospital_identity;Password=<PASSWORD>" --project src/Hospital.Identity
dotnet user-secrets set "Authentication:DevTokenClientSecret" "<LOCAL-DEV-TOKEN-SECRET>" --project src/Hospital.Identity
dotnet user-secrets set "Authentication:BffClientSecret" "<LOCAL-BFF-SECRET>" --project src/Hospital.Identity

dotnet user-secrets set "Authentication:ClientSecret" "<LOCAL-BFF-SECRET>" --project src/Hospital.Bff
```

The matching values must be identical across the API/Identity and Identity/BFF pairs.

## Start

```powershell
docker compose up -d
dotnet restore HospitalBackend.slnf
dotnet ef database update --project src/Hospital.Infrastructure --startup-project src/Hospital.Api --context HospitalDbContext
dotnet ef database update --project src/Hospital.Identity --startup-project src/Hospital.Identity --context ApplicationDbContext
dotnet run --project src/Hospital.Identity
dotnet run --project src/Hospital.Api
dotnet run --project src/Hospital.Bff
```

In separate terminals:

```powershell
npm ci --prefix frontend/shared
npm ci --prefix frontend/admin-portal
npm run dev --prefix frontend/admin-portal

npm ci --prefix frontend/user-portal
npm run dev --prefix frontend/user-portal

dotnet run --project desktop/Hospital.Admin.Desktop
```

| Service | URL |
|---|---|
| Identity | https://localhost:7001 |
| Swagger/API | https://localhost:7002/swagger |
| BFF | https://localhost:7003 |
| Admin Portal | http://localhost:5173 |
| Patient Portal | http://localhost:5174 |

Development identities are documented in [LOGIN-CREDENTIALS.md](LOGIN-CREDENTIALS.md). Startup is idempotent: migrations and seed records are verified when the Development services start.
