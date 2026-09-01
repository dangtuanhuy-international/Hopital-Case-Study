# Hospital Management

Production-style .NET 8 modular monolith using Clean Architecture, CQRS/MediatR, FluentValidation, EF Core/PostgreSQL, OpenIddict + ASP.NET Core Identity, Swagger OAuth, and a cookie-based BFF. The backend exposes versioned REST APIs and keeps business rules independent from persistence and web concerns.

```text
Browser -> Hospital.Bff ----> Hospital.Identity -> hospital_identity_db
              |                         (OIDC code + PKCE)
              +-> Hospital.Api -> Application -> Domain
                        |              ^
                        +-> Infrastructure -> hospital_db
```

## Projects

- `Hospital.Domain`: 70 useful hospital entities, rules, enums, exceptions.
- `Hospital.Application`: CQRS commands/queries, validators, service contracts, generic repository and Unit of Work abstractions, workflow handlers, and MediatR pipeline behaviors.
- `Hospital.Infrastructure`: EF Core contexts/configurations, service and repository implementations, Unit of Work, audit capture, PostgreSQL stored procedures/functions, migrations, and sample data seeds.
- `Hospital.Api`: versioned REST APIs, JWT policies, Problem Details middleware, Swagger/OpenAPI, security headers, and health endpoints.
- `Hospital.Identity`: maintained OpenIddict authorization server, Identity UI, roles/users/clients.
- `Hospital.Bff`: code+PKCE OIDC, secure HttpOnly cookie, CSRF token, API relay.
- Three xUnit projects cover unit, API integration, and dependency architecture rules.

This dependency direction is the core of the Clean Architecture design: Domain has no infrastructure dependency; Application coordinates use cases over Domain contracts; Infrastructure implements persistence and external services; API, Identity, and BFF are delivery hosts.

## Prerequisites

- Visual Studio 2022 17.8 or newer with the ASP.NET and web development workload, or a compatible editor.
- .NET 8 runtime. The checked-in `global.json` currently selects SDK 10.0.400, which can build the `net8.0` projects.
- PostgreSQL 16, either locally or through Docker Desktop.
- EF Core CLI tools for manual migration commands: `dotnet tool install --global dotnet-ef`.

## Configure local secrets

Committed configuration intentionally contains no passwords, client secrets, or connection strings. For local Development, configure each host's ASP.NET Core User Secrets store:

```powershell
dotnet user-secrets set "ConnectionStrings:HospitalDatabase" "<YOUR_HOSPITAL_POSTGRES_CONNECTION_STRING>" --project src/Hospital.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_IDENTITY_POSTGRES_CONNECTION_STRING>" --project src/Hospital.Identity
dotnet user-secrets set "Seed:Password" "<YOUR_LOCAL_SEED_PASSWORD>" --project src/Hospital.Identity
dotnet user-secrets set "Authentication:ClientSecret" "<YOUR_LOCAL_BFF_CLIENT_SECRET>" --project src/Hospital.Bff
```

User Secrets are stored outside the repository in the current operating-system user profile. Environment variables are also supported, using double underscores between configuration sections (for example, `ConnectionStrings__HospitalDatabase`). Never use User Secrets as a production secret store.

To start fresh PostgreSQL containers, copy `docker-compose.override.example.yml` to the ignored `docker-compose.override.yml`, replace its placeholders locally, and run `docker compose up -d`. Alternatively set the `HOSPITAL_POSTGRES_PASSWORD` and `IDENTITY_POSTGRES_PASSWORD` environment variables before using the committed Compose file.

## Build and start locally

```powershell
docker compose up -d
dotnet restore HospitalManagement.sln
dotnet build HospitalManagement.sln
dotnet ef database update --project src/Hospital.Infrastructure --startup-project src/Hospital.Api --context HospitalDbContext
dotnet ef database update --project src/Hospital.Identity --startup-project src/Hospital.Identity --context ApplicationDbContext
dotnet test HospitalManagement.sln
```

The API initializer safely creates and idempotently seeds a development database; production never auto-migrates. EF Core migrations create both schemas, PostgreSQL routines, and seed/sample data. Additional verification SQL is in `scripts/verify-databases.sql`.

In Visual Studio choose solution properties > Multiple startup projects and start `Hospital.Identity`, `Hospital.Api`, and `Hospital.Bff`. URLs: Identity `https://localhost:7001`, Swagger `https://localhost:7002/swagger`, BFF `https://localhost:7003`.

Development identities and their password are created from the local `Seed:Password` secret. Never use development credentials in production. Swagger uses the public PKCE client `hospital-swagger`; click **Authorize**, then log in through the IdentityServer UI. The BFF begins at `/bff/login`, exposes `/bff/profile`, `/bff/csrf`, and relays `/bff/api/*` without exposing tokens to browser JavaScript. In Development only, `POST /api/dev/auth/token` accepts a locally configured seeded user's email and password and relays a real OpenIddict password grant; the endpoint is not mapped in Production.

## API

All 81 business entities have exact `/api/v1/{resource}` collection and item routes with GET, GET-by-ID, HEAD, POST, PUT, DELETE, and OPTIONS coverage through MediatR CQRS. `GET /health`, `/health/ready`, `/health/live` provide health probes. See [the complete table-to-API matrix](docs/table-api-mapping.md) and [live seed coverage](docs/seed-coverage.md).

Stored-function backed operations include dashboard statistics and available beds; the inventory adjustment endpoint calls a transactional PostgreSQL procedure. Migration SQL also installs patient/appointment search, invoice total, schedule, and discharge routines. See [API notes](docs/api.md) and [database notes](docs/database.md).

Example (with a token):

```bash
curl -H "Authorization: Bearer $TOKEN" "https://localhost:7002/api/v1/patients?pageNumber=1&pageSize=20"
curl -X POST -H "Authorization: Bearer $TOKEN" -H "Content-Type: application/json" https://localhost:7002/api/v1/patients -d '{"medicalRecordNumber":"MRN-2","firstName":"Grace","lastName":"Hopper","dateOfBirth":"1906-12-09","gender":"Female"}'
```

If restore cannot read the user profile in a restricted shell, set `DOTNET_CLI_HOME`, `APPDATA`, and `NUGET_PACKAGES` to writable workspace directories. Integration API tests need no running PostgreSQL for security/liveness cases; database container tests require Docker.

## Tests and documentation

Run all unit, integration, and architecture tests with `dotnet test HospitalManagement.sln`. Unit tests cover Domain/Application behavior, integration tests exercise the API and PostgreSQL-backed behavior (using Testcontainers when Docker is available), and architecture tests enforce layer boundaries. More detail is available in `docs/testing.md`, `docs/architecture.md`, `docs/authentication.md`, and `docs/database.md`.
